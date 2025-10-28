using Microsoft.AspNetCore.Mvc;
using OptionsPatternExample.Models;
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
        public IActionResult SendEmail(Email email)
        {
            _emailService.SendEmail(email.To, email.Subject, email.Body);
            ViewBag.Message = "Email sent successfully!";
            return View(nameof(Index));
        }
    }
}
