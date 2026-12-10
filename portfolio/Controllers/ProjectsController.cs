using Microsoft.AspNetCore.Mvc;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ProjectRepository _projectRepository;
        private readonly CourseRepository _courseRepository;
        private readonly ProjectImageRepository _imageRepository;

        public ProjectsController(
            ProjectRepository projectRepository,
            CourseRepository courseRepository,
            ProjectImageRepository imageRepository)
        {
            _projectRepository = projectRepository;
            _courseRepository = courseRepository;
            _imageRepository = imageRepository;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectRepository.GetAllAsync();

            var projectImages = new Dictionary<int, List<ProjectImage>>();

            foreach (var project in projects)
            {
                projectImages[project.ProjectId] =
                    await _imageRepository.GetByProjectIdAsync(project.ProjectId);
            }

            ViewBag.ProjectImages = projectImages;

            return View(projects);
        }


        public async Task<IActionResult> ByCourse(int id)
        {
            var courses = await _courseRepository.GetAllAsync();
            var course = courses.FirstOrDefault(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            var projects = await _projectRepository.GetByCourseIdAsync(id);

            // Load images for each project in this course.
            var projectImages = new Dictionary<int, List<ProjectImage>>();

            foreach (var project in projects)
            {
                projectImages[project.ProjectId] =
                    await _imageRepository.GetByProjectIdAsync(project.ProjectId);
            }

            ViewBag.ProjectImages = projectImages;
            ViewBag.CourseName = course.CourseName;
            ViewBag.CourseCode = course.CourseCode;

            return View(projects);
        }


        public async Task<IActionResult> Details(int id)
        {
            var project = (await _projectRepository.GetAllAsync())
                .FirstOrDefault(p => p.ProjectId == id);

            if (project == null)
            {
                return NotFound();
            }

            var images = await _imageRepository.GetByProjectIdAsync(id);

            ViewBag.Images = images;

            return View(project);
        }
    }
}