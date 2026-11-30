using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Input;
using Questify.Data;
using Questify.Models;
using Questify.Services;

namespace Questify.ViewModels
{
    public enum TodoFilter
    {
        All,
        Active,
        Done,
    }

    public class MainViewModel : ObservableObject
    {
        private static readonly CultureInfo Korean = new("ko-KR");

        private readonly DatabaseService _db;
        private readonly IDialogService _dialogs;
        private List<TodoItemViewModel> _all = new();

        private DateOnly _selectedDate = DateOnly.FromDateTime(DateTime.Today);
        private TodoFilter _filter = TodoFilter.All;
        private bool _isCalendarOpen;

        public MainViewModel(DatabaseService db, IDialogService dialogs)
        {
            _db = db;
            _dialogs = dialogs;

            PrevDayCommand = new AsyncRelayCommand(_ => ChangeDateAsync(SelectedDate.AddDays(-1)));
            NextDayCommand = new AsyncRelayCommand(_ => ChangeDateAsync(SelectedDate.AddDays(1)));
            TodayCommand = new AsyncRelayCommand(_ => ChangeDateAsync(DateOnly.FromDateTime(DateTime.Today)));
            SetFilterCommand = new RelayCommand(p =>
            {
                if (p is TodoFilter f) Filter = f;
                else if (p is string s && Enum.TryParse(s, out TodoFilter parsed)) Filter = parsed;
            });

            AddCommand = new AsyncRelayCommand(_ => AddAsync());
            EditCommand = new AsyncRelayCommand(p => EditAsync(p as TodoItemViewModel));
            ToggleDoneCommand = new AsyncRelayCommand(p => ToggleDoneAsync(p as TodoItemViewModel));
            DeleteCommand = new AsyncRelayCommand(p => DeleteAsync(p as TodoItemViewModel));
            ClearDoneCommand = new AsyncRelayCommand(_ => ClearDoneAsync(), _ => DoneCount > 0);
            OpenDataFolderCommand = new RelayCommand(_ => OpenDataFolder());
            AboutCommand = new RelayCommand(_ => ShowAbout());
        }

        public ObservableCollection<TodoItemViewModel> Items { get; } = new();

        public ICommand PrevDayCommand { get; }
        public ICommand NextDayCommand { get; }
        public ICommand TodayCommand { get; }
        public ICommand SetFilterCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand ToggleDoneCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearDoneCommand { get; }
        public ICommand OpenDataFolderCommand { get; }
        public ICommand AboutCommand { get; }

        public DateOnly SelectedDate
        {
            get => _selectedDate;
            private set
            {
                if (!SetProperty(ref _selectedDate, value)) return;
                OnPropertyChanged(nameof(DateText));
                OnPropertyChanged(nameof(IsToday));
                OnPropertyChanged(nameof(CalendarDate));
            }
        }

        /// <summary>달력 컨트롤과 양방향 바인딩되는 값.</summary>
        public DateTime? CalendarDate
        {
            get => SelectedDate.ToDateTime(TimeOnly.MinValue);
            set
            {
                if (value is null) return;
                IsCalendarOpen = false;
                _ = SafeChangeDateAsync(DateOnly.FromDateTime(value.Value));
            }
        }

        public string DateText
        {
            get
            {
                var text = SelectedDate.ToString("yyyy년 M월 d일 (ddd)", Korean);
                var diff = SelectedDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
                return diff switch
                {
                    0 => $"{text} · 오늘",
                    1 => $"{text} · 내일",
                    -1 => $"{text} · 어제",
                    _ => text,
                };
            }
        }

        public bool IsToday => SelectedDate == DateOnly.FromDateTime(DateTime.Today);

        public bool IsCalendarOpen
        {
            get => _isCalendarOpen;
            set => SetProperty(ref _isCalendarOpen, value);
        }

        public TodoFilter Filter
        {
            get => _filter;
            set
            {
                if (!SetProperty(ref _filter, value)) return;
                ApplyFilter();
            }
        }

        public int TotalCount => _all.Count;
        public int DoneCount => _all.Count(t => t.IsDone);
        public int ActiveCount => TotalCount - DoneCount;
        public double Progress => TotalCount == 0 ? 0 : (double)DoneCount / TotalCount;
        public bool IsEmpty => Items.Count == 0;

        public string EmptyMessage => Filter switch
        {
            TodoFilter.Active when TotalCount > 0 => "모든 할 일을 끝냈어요!",
            TodoFilter.Done => "아직 완료한 할 일이 없어요",
            _ => "할 일이 없어요\n아래 + 추가 버튼으로 만들어 보세요",
        };

        public async Task LoadAsync()
        {
            var items = await _db.GetByDateAsync(SelectedDate);
            _all = items.Select(i => new TodoItemViewModel(i)).ToList();
            ApplyFilter();
        }

        private async Task ChangeDateAsync(DateOnly date)
        {
            SelectedDate = date;
            await LoadAsync();
        }

        private async Task SafeChangeDateAsync(DateOnly date)
        {
            try
            {
                await ChangeDateAsync(date);
            }
            catch (Exception ex)
            {
                _dialogs.ShowInfo($"불러오는 중 오류가 발생했습니다.\n\n{ex.Message}");
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<TodoItemViewModel> visible = Filter switch
            {
                TodoFilter.Active => _all.Where(t => !t.IsDone),
                TodoFilter.Done => _all.Where(t => t.IsDone),
                _ => _all,
            };

            Items.Clear();
            foreach (var item in visible) Items.Add(item);

            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(DoneCount));
            OnPropertyChanged(nameof(ActiveCount));
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(EmptyMessage));
        }

        private async Task AddAsync()
        {
            var created = _dialogs.ShowTodoEditor(null, SelectedDate);
            if (created == null) return;

            await _db.AddAsync(created);
            await ChangeDateAsync(created.DueDate);
        }

        private async Task EditAsync(TodoItemViewModel? item)
        {
            if (item == null) return;

            var edited = _dialogs.ShowTodoEditor(item.Model, SelectedDate);
            if (edited == null) return;

            await _db.UpdateAsync(edited);
            await ChangeDateAsync(edited.DueDate);
        }

        private async Task ToggleDoneAsync(TodoItemViewModel? item)
        {
            if (item == null) return;

            item.IsDone = !item.IsDone;
            await _db.UpdateIsDoneAsync(item.Id, item.IsDone);
            await LoadAsync();
        }

        private async Task DeleteAsync(TodoItemViewModel? item)
        {
            if (item == null) return;
            if (!_dialogs.Confirm($"'{item.Title}'을(를) 삭제할까요?")) return;

            await _db.DeleteAsync(item.Id);
            await LoadAsync();
        }

        private async Task ClearDoneAsync()
        {
            if (!_dialogs.Confirm($"이 날짜의 완료된 할 일 {DoneCount}개를 삭제할까요?")) return;

            await _db.DeleteDoneByDateAsync(SelectedDate);
            await LoadAsync();
        }

        private static void OpenDataFolder()
        {
            Directory.CreateDirectory(AppDbContext.DataFolder);
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{AppDbContext.DataFolder}\"") { UseShellExecute = true });
        }

        private void ShowAbout()
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";
            _dialogs.ShowInfo($"Questify v{version}\n\n날짜별 할 일 관리\n\n데이터 위치:\n{AppDbContext.DbPath}");
        }
    }
}
