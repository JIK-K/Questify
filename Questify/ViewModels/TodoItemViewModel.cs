using Questify.Models;

namespace Questify.ViewModels
{
    public class TodoItemViewModel : ObservableObject
    {
        public TodoItemViewModel(TodoItem model)
        {
            Model = model;
        }

        public TodoItem Model { get; }

        public int Id => Model.Id;
        public string Title => Model.Title;
        public string TimeText => Model.DueTime.ToString("HH:mm");

        public bool IsDone
        {
            get => Model.IsDone;
            set
            {
                if (Model.IsDone == value) return;
                Model.IsDone = value;
                OnPropertyChanged();
            }
        }
    }
}
