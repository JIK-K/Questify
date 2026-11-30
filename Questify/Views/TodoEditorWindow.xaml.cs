using System.Windows;
using System.Windows.Controls;
using Questify.Models;

namespace Questify.Views
{
    public partial class TodoEditorWindow : Window
    {
        private readonly TodoItem? _existing;

        public TodoEditorWindow(TodoItem? existing, DateOnly defaultDate)
        {
            InitializeComponent();
            _existing = existing;

            Title = existing == null ? "새 할 일" : "할 일 수정";

            var date = existing?.DueDate ?? defaultDate;
            var time = existing?.DueTime ?? DefaultTimeFor(date);

            TitleBox.Text = existing?.Title ?? string.Empty;
            DueDatePicker.SelectedDate = date.ToDateTime(TimeOnly.MinValue);

            for (var h = 0; h < 24; h++) HourBox.Items.Add(h.ToString("00"));
            var minutes = Enumerable.Range(0, 12).Select(i => i * 5).ToList();
            if (!minutes.Contains(time.Minute))
            {
                minutes.Add(time.Minute);
                minutes.Sort();
            }
            foreach (var m in minutes) MinuteBox.Items.Add(m.ToString("00"));

            HourBox.SelectedItem = time.Hour.ToString("00");
            MinuteBox.SelectedItem = time.Minute.ToString("00");

            Loaded += (_, _) =>
            {
                TitleBox.Focus();
                TitleBox.SelectAll();
            };
        }

        /// <summary>저장 버튼을 누르면 채워진다. 기존 항목은 건드리지 않고 복사본을 돌려준다.</summary>
        public TodoItem? Result { get; private set; }

        /// <summary>오늘이면 지금 이후 가장 가까운 5분 단위, 다른 날이면 09:00.</summary>
        private static TimeOnly DefaultTimeFor(DateOnly date)
        {
            if (date != DateOnly.FromDateTime(DateTime.Today)) return new TimeOnly(9, 0);

            var now = DateTime.Now;
            var totalMinutes = (now.Hour * 60 + now.Minute + 4) / 5 * 5;
            if (totalMinutes >= 24 * 60) totalMinutes = 23 * 60 + 55;
            return new TimeOnly(totalMinutes / 60, totalMinutes % 60);
        }

        private void TitleBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TitleBox.Text))
                ErrorText.Visibility = Visibility.Collapsed;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var title = TitleBox.Text.Trim();
            if (title.Length == 0)
            {
                ErrorText.Visibility = Visibility.Visible;
                TitleBox.Focus();
                return;
            }

            var date = DueDatePicker.SelectedDate is DateTime picked
                ? DateOnly.FromDateTime(picked)
                : _existing?.DueDate ?? DateOnly.FromDateTime(DateTime.Today);

            var hour = int.Parse((string)HourBox.SelectedItem);
            var minute = int.Parse((string)MinuteBox.SelectedItem);

            Result = new TodoItem
            {
                Id = _existing?.Id ?? 0,
                Title = title,
                DueDate = date,
                DueTime = new TimeOnly(hour, minute),
                IsDone = _existing?.IsDone ?? false,
                CreatedAt = _existing?.CreatedAt ?? DateTime.Now,
            };
            DialogResult = true;
        }
    }
}
