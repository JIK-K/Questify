using Questify.Models;

namespace Questify.Services
{
    public interface IDialogService
    {
        /// <summary>추가/수정 창을 띄운다. existing이 null이면 추가 모드. 취소하면 null.</summary>
        TodoItem? ShowTodoEditor(TodoItem? existing, DateOnly defaultDate);

        bool Confirm(string message);

        void ShowInfo(string message);
    }
}
