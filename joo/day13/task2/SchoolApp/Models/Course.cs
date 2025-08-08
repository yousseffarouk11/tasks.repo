using System.ComponentModel.DataAnnotations;

namespace SchoolApp.Models
{
    public class Course
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;
        
        // Navigation property for One-to-Many relationship
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
} 