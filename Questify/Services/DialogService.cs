using System.Windows;
using Questify.Models;
using Questify.Views;

namespace Questify.Services
{
    public class DialogService : IDialogService
    {
        private static Window? Owner => Application.Current?.MainWindow;

        public TodoItem? ShowTodoEditor(TodoItem? existing, DateOnly defaultDate)
        {
            var window = new TodoEditorWindow(existing, defaultDate) { Owner = Owner };
            if (Owner?.Topmost == true) window.Topmost = true;
            return window.ShowDialog() == true ? window.Result : null;
        }

        public bool Confirm(string message)
        {
            var result = Owner != null
                ? MessageBox.Show(Owner, message, "Questify", MessageBoxButton.YesNo, MessageBoxImage.Question)
                : MessageBox.Show(message, "Questify", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        public void ShowInfo(string message)
        {
            if (Owner != null)
                MessageBox.Show(Owner, message, "Questify", MessageBoxButton.OK, MessageBoxImage.Information);
            else
                MessageBox.Show(message, "Questify", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
