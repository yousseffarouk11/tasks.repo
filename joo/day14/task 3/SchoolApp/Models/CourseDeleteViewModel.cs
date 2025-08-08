using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SchoolApp.Models
{
    public class CourseDeleteViewModel
    {
        public Course Course { get; set; }
        public List<Course> OtherCourses { get; set; } = new List<Course>();

        // Option: "delete" or "transfer"
        [Required]
        public string DeleteOption { get; set; } = "delete";

        // Only required if DeleteOption == "transfer"
        public int? TargetCourseId { get; set; }
    }
}
