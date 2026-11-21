
using Microsoft.AspNetCore.Mvc;
using portfolio.Models;
using portfolio.Services;

namespace portfolio.Controllers
{
    public class ContactController : Controller
    {
        private readonly EmailSender _emailSender;
        private readonly ILogger<ContactController> _logger;

        public ContactController(
            EmailSender emailSender,
            ILogger<ContactController> logger)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactForm form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            try
            {
                await _emailSender.SendAsync(
                    form.SenderEmail,
                    form.Subject,
                    form.Message);

                TempData["ContactSuccess"] =
                    "Your message was sent successfully. Thank you for reaching out!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The portfolio contact form could not send an email.");

                ModelState.AddModelError(
                    string.Empty,
                    "We couldn't send your message right now. Please try again later.");

                return View(form);
            }
        }
    }
}
