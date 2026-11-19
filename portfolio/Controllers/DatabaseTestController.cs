using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers
{
    public class DatabaseTestController : Controller
    {
        private readonly ProjectImageRepository _imageRepository;

        public DatabaseTestController(ProjectImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        public async Task<IActionResult> Index()
        {
            var images = await _imageRepository.GetByProjectIdAsync(1);

            return View(images);
        }
    }
}