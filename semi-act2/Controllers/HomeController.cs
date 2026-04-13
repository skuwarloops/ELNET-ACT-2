using Microsoft.AspNetCore.Mvc;

namespace AppWithValidation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role") ?? "Guest";
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        public IActionResult SetRole(string role)
        {
            HttpContext.Session.SetString("Role", role ?? "Guest");
            return RedirectToAction("Index");
        }
    }
}
