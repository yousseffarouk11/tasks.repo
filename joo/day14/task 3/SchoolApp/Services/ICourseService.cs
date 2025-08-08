using SchoolApp.Models;

namespace SchoolApp.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course> UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(int id);
        Task<bool> CourseExistsAsync(int id);
        Task CascadeDeleteCourseAsync(int courseId);
        Task TransferStudentsAndDeleteCourseAsync(int courseId, int targetCourseId);
    }
} 