using Microsoft.AspNetCore.Mvc;
using SchoolApp.Models;
using SchoolApp.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolApp.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: Course
        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return View(courses);
        }

        // GET: Course/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseService.GetCourseByIdAsync(id.Value);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Course/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Course course)
        {
            if (ModelState.IsValid)
            {
                await _courseService.CreateCourseAsync(course);
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Course/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseService.GetCourseByIdAsync(id.Value);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }

        // POST: Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Course course)
        {
            if (id != course.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _courseService.UpdateCourseAsync(course);
                }
                catch (Exception)
                {
                    if (!await _courseService.CourseExistsAsync(course.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Course/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _courseService.GetCourseByIdAsync(id.Value);
            if (course == null)
            {
                return NotFound();
            }

            // Get all other courses for transfer dropdown
            var allCourses = await _courseService.GetAllCoursesAsync();
            var otherCourses = allCourses.Where(c => c.Id != course.Id).ToList();

            var viewModel = new CourseDeleteViewModel
            {
                Course = course,
                OtherCourses = otherCourses
            };

            return View(viewModel);
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CourseDeleteViewModel model)
        {
            if (model.DeleteOption == "delete")
            {
                // Cascade delete: remove all students, then the course
                await _courseService.CascadeDeleteCourseAsync(id);
            }
            else if (model.DeleteOption == "transfer" && model.TargetCourseId.HasValue)
            {
                await _courseService.TransferStudentsAndDeleteCourseAsync(id, model.TargetCourseId.Value);
            }
            else
            {
                // Invalid option
                return BadRequest();
            }
            return RedirectToAction(nameof(Index));
        }
    }
} 