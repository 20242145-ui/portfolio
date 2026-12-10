using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCoursesController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly ILogger<AdminCoursesController> _logger;

        public AdminCoursesController(
            CourseRepository courseRepository,
            ILogger<AdminCoursesController> logger)
        {
            _courseRepository = courseRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            return View(courses);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Course());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                return View(course);
            }

            try
            {
                await _courseRepository.CreateAsync(course);
                TempData["Success"] = "Course created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                ModelState.AddModelError(
                    nameof(course.CourseCode),
                    "A course with this course code already exists.");
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating a course.");
                ModelState.AddModelError(
                    string.Empty,
                    "The course could not be created. Please try again.");
                return View(course);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.CourseId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(course);
            }

            try
            {
                var updated = await _courseRepository.UpdateAsync(course);

                if (!updated)
                {
                    return NotFound();
                }

                TempData["Success"] = "Course updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                ModelState.AddModelError(
                    nameof(course.CourseCode),
                    "A course with this course code already exists.");
                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating a course.");
                ModelState.AddModelError(
                    string.Empty,
                    "The course could not be updated. Please try again.");
                return View(course);
            }
        }
       //----------------------------------------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _courseRepository.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }

                TempData["Success"] = "Course deleted successfully.";
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                TempData["Error"] =
                    "This course cannot be deleted because it is linked to existing projects.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting a course.");
                TempData["Error"] = "The course could not be deleted. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }
        //--------------------------------------------------------------------------------------------------
    }
}