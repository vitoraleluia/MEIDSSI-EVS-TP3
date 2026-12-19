using Microsoft.AspNetCore.Mvc;
using Registo.Site.Models;
using System.Diagnostics;

namespace Registo.Site.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new RegistrationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(RegistrationViewModel registration)
        {
            if (ModelState.IsValid)
            {
                return Ok("OK");
            }

            var errors = ModelState.Values.SelectMany(entry => entry.Errors);
            var message = errors.All(error => error.ErrorMessage == RegistrationViewModel.NifEntityTypeMismatchMessage)
                ? RegistrationViewModel.NifEntityTypeMismatchMessage
                : "Dados Inválidos";

            return UnprocessableEntity(message);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
