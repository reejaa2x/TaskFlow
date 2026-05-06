using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public DateTime? Deadline { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;

        public bool IsCompleted { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }
}