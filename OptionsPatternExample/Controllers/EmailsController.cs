using Microsoft.AspNetCore.Mvc;
using OptionsPatternExample.Service;

namespace OptionsPatternExample.Controllers
{
    public class EmailsController : Controller
    {
        private readonly IEmailService _emailService;
        public EmailsController(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SendEmail()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendEmailConfirmed()
        {
            _emailService.SendEmail("mounika.chittemsetty@gmail.com", "Test", "Options Pattern Example");
            ViewBag.Message = "Email sent successfully!";
            return View("Index");
        }
    }
}
