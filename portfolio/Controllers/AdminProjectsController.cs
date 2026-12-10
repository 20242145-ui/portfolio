using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProjectsController : Controller
    {
        private readonly ProjectRepository _projectRepository;
        private readonly ProjectImageRepository _projectImageRepository;
        private readonly CourseRepository _courseRepository;
        private readonly ILogger<AdminProjectsController> _logger;

        public AdminProjectsController(
            ProjectRepository projectRepository,
            ProjectImageRepository projectImageRepository,
            CourseRepository courseRepository,
            ILogger<AdminProjectsController> logger)
        {
            _projectRepository = projectRepository;
            _projectImageRepository = projectImageRepository;
            _courseRepository = courseRepository;
            _logger = logger;
        }


        public async Task<IActionResult> Index()
        {
            var projects = await _projectRepository.GetAllAsync();

            var projectImages = new Dictionary<int, List<ProjectImage>>();

            foreach (var project in projects)
            {
                projectImages[project.ProjectId] =
                    await _projectImageRepository.GetByProjectIdAsync(project.ProjectId);
            }

            ViewBag.ProjectImages = projectImages;

            return View(projects);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCoursesAsync();
            return View(new Project());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project, string? imageUrls)
        {
            var allowedCategories = new[]
            {
        "Course Project",
        "Portfolio",
        "Activities"
    };

            if (!allowedCategories.Contains(project.Category))
            {
                ModelState.AddModelError(
                    nameof(project.Category),
                    "Please select a valid category.");
            }

            // Split image URLs, one URL per line.
            var urls = (imageUrls ?? string.Empty)
                .Split(new[] { "\r\n", "\n" },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(url => url.Trim())
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .ToList();

            // At least one image is required.
            if (urls.Count == 0)
            {
                ModelState.AddModelError(
                    "imageUrls",
                    "Please provide at least one project image URL.");
            }

            // Validate every image URL.
            for (int i = 0; i < urls.Count; i++)
            {
                if (!Regex.IsMatch(
                    urls[i],
                    @"^https?://[^\s]+$",
                    RegexOptions.IgnoreCase))
                {
                    ModelState.AddModelError(
                        "imageUrls",
                        $"Image URL on line {i + 1} is invalid.");
                }
            }

            // Reject duplicate image URLs.
            if (urls.Distinct(StringComparer.OrdinalIgnoreCase).Count() != urls.Count)
            {
                ModelState.AddModelError(
                    "imageUrls",
                    "Duplicate image URLs are not allowed.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCoursesAsync();
                ViewBag.ImageUrls = imageUrls;
                return View(project);
            }

            try
            {
                // Save project and all images in one transaction.
                await _projectRepository.CreateWithImagesAsync(project, urls);

                TempData["Success"] = "Project created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                ModelState.AddModelError(
                    nameof(project.CourseId),
                    "Please select a valid course.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                ModelState.AddModelError(
                    "imageUrls",
                    "One or more image URLs already exist for this project.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project and images.");

                ModelState.AddModelError(
                    string.Empty,
                    "The project could not be created. Please try again.");
            }

            await LoadCoursesAsync();
            ViewBag.ImageUrls = imageUrls;

            return View(project);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Project project,
            string? imageUrls,
            List<int>? removeImageIds)
        {
            if (id != project.ProjectId)
            {
                return BadRequest();
            }

            var allowedCategories = new[]
            {
        "Course Project",
        "Portfolio",
        "Activities"
    };

            if (!allowedCategories.Contains(project.Category))
            {
                ModelState.AddModelError(
                    nameof(project.Category),
                    "Please select a valid category.");
            }

            var urls = (imageUrls ?? string.Empty)
    .Split(new[] { "\r\n", "\n" },
        StringSplitOptions.RemoveEmptyEntries)
    .Select(url => url.Trim())
    .Where(url => !string.IsNullOrWhiteSpace(url))
    .ToList();

            for (int i = 0; i < urls.Count; i++)
            {
                if (!Regex.IsMatch(
                    urls[i],
                    @"^https?://[^\s]+$",
                    RegexOptions.IgnoreCase))
                {
                    ModelState.AddModelError(
                        "imageUrls",
                        $"Image URL on line {i + 1} is invalid.");
                }
            }

            if (urls.Distinct(StringComparer.OrdinalIgnoreCase).Count() != urls.Count)
            {
                ModelState.AddModelError(
                    "imageUrls",
                    "Duplicate image URLs are not allowed.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCoursesAsync();
                ViewBag.Images =
                    await _projectImageRepository.GetByProjectIdAsync(id);
                ViewBag.ImageUrls = imageUrls;

                return View(project);
            }

            try
            {
                var updated = await _projectRepository.UpdateWithImagesAsync(
                    project,
                    urls,
                    removeImageIds ?? new List<int>());

                if (!updated)
                {
                    return NotFound();
                }

                TempData["Success"] =
                    "Project details and images updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                ModelState.AddModelError(
                    nameof(project.CourseId),
                    "Please select a valid course.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                ModelState.AddModelError(
                    "imageUrls",
                    "One or more image URLs already exist for this project.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project and images.");

                ModelState.AddModelError(
                    string.Empty,
                    "The project could not be updated. Please try again.");
            }

            await LoadCoursesAsync();
            ViewBag.Images =
                await _projectImageRepository.GetByProjectIdAsync(id);
            ViewBag.ImageUrls = imageUrls;

            return View(project);
        }




        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            await LoadCoursesAsync();

            ViewBag.Images = await _projectImageRepository.GetByProjectIdAsync(id);

            return View(project);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _projectRepository.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }

                TempData["Success"] = "Project deleted successfully.";
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                TempData["Error"] =
                    "This project cannot be deleted because it is linked to existing records.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting a project.");
                TempData["Error"] = "The project could not be deleted. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ManageImages(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            ViewBag.Project = project;
            ViewBag.Images = await _projectImageRepository.GetByProjectIdAsync(id);

            return View(new ProjectImage { ProjectId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(ProjectImage image)
        {
            var project = await _projectRepository.GetByIdAsync(image.ProjectId);

            if (project == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Project = project;
                ViewBag.Images = await _projectImageRepository.GetByProjectIdAsync(image.ProjectId);
                return View("ManageImages", image);
            }

            try
            {
                await _projectImageRepository.CreateAsync(image);
                TempData["Success"] = "Project image added successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding a project image.");
                TempData["Error"] = "The image could not be added. Please try again.";
            }

            return RedirectToAction(nameof(ManageImages), new { id = image.ProjectId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int id, int projectId)
        {
            try
            {
                var deleted = await _projectImageRepository.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }

                TempData["Success"] = "Project image deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting a project image.");
                TempData["Error"] = "The image could not be deleted. Please try again.";
            }

            return RedirectToAction(nameof(ManageImages), new { id = projectId });
        }

        private async Task LoadCoursesAsync()
        {
            ViewBag.Courses = await _courseRepository.GetAllAsync();
        }
    }
}