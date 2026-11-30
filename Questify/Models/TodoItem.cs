namespace Questify.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public TimeOnly DueTime { get; set; } = TimeOnly.FromDateTime(DateTime.Now);
        public bool IsDone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
