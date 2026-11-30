using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Questify.ViewModels;

namespace Questify.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            Loaded += async (_, _) =>
            {
                try
                {
                    await _viewModel.LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"할 일을 불러오지 못했습니다.\n\n{ex.Message}", "Questify",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            var menu = MenuButton.ContextMenu;
            menu.DataContext = DataContext;
            menu.PlacementTarget = MenuButton;
            menu.Placement = PlacementMode.Bottom;
            menu.IsOpen = true;
        }

        private void TopmostMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Topmost = TopmostMenuItem.IsChecked;
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2) return;
            if (sender is FrameworkElement { DataContext: TodoItemViewModel item }
                && _viewModel.EditCommand.CanExecute(item))
            {
                _viewModel.EditCommand.Execute(item);
                e.Handled = true;
            }
        }

        private void CalendarPopup_Opened(object? sender, EventArgs e)
        {
            DateCalendar.DisplayDate = _viewModel.SelectedDate.ToDateTime(TimeOnly.MinValue);
        }

        // Calendar는 날짜를 누른 뒤 마우스 캡처를 놓지 않아 다음 클릭이 한 번 씹힌다. 직접 풀어준다.
        private void DateCalendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.Captured is CalendarItem || Mouse.Captured is CalendarDayButton)
            {
                Mouse.Capture(null);
            }
        }
    }
}
