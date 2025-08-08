using System.ComponentModel.DataAnnotations;

namespace todo.Models
{
    public class ToDoTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
    }
} 