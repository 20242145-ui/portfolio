
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using portfolio.Models;
using portfolio.Data;

namespace portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProjectRepository _projectRepository;
        private readonly ProjectImageRepository _projectImageRepository;

        public HomeController(
            ILogger<HomeController> logger,
            ProjectRepository projectRepository,
            ProjectImageRepository projectImageRepository)
        {
            _logger = logger;
            _projectRepository = projectRepository;
            _projectImageRepository = projectImageRepository;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectRepository.GetAllAsync();

            var projectImages = new Dictionary<int, List<ProjectImage>>();

            foreach (var project in projects)
            {
                var images = await _projectImageRepository
                    .GetByProjectIdAsync(project.ProjectId);

                projectImages[project.ProjectId] = images;
            }

            ViewBag.ProjectImages = projectImages;

            return View(projects);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
