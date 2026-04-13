using AppWithValidation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppWithValidation.Controllers
{
    public class UsersController : Controller
    {
        private string CurrentRole => HttpContext.Session.GetString("Role") ?? "Guest";

        public IActionResult Index(string? search, string? sortBy)
        {
            ViewBag.Role = CurrentRole;
            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;

            var users = DataStore.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                users = users.Where(u =>
                    u.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(search, StringComparison.OrdinalIgnoreCase));

            users = sortBy switch
            {
                "name" => users.OrderBy(u => u.Name),
                "age" => users.OrderBy(u => u.Age),
                "date" => users.OrderByDescending(u => u.CreatedAt),
                _ => users.OrderBy(u => u.Id)
            };

            return View(users.ToList());
        }

        public IActionResult Create()
        {
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            ViewBag.Role = CurrentRole;
            ViewBag.Courses = DataStore.Courses;
            return View(new UserModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserModel model)
        {
            ViewBag.Role = CurrentRole;
            ViewBag.Courses = DataStore.Courses;
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            model.Id = DataStore.NextUserId();
            model.CreatedAt = DateTime.Now;
            DataStore.Users.Add(model);
            TempData["Success"] = $"User '{model.Name}' added successfully.";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            ViewBag.Role = CurrentRole;
            ViewBag.Courses = DataStore.Courses;
            var user = DataStore.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserModel model)
        {
            ViewBag.Role = CurrentRole;
            ViewBag.Courses = DataStore.Courses;
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            var existing = DataStore.Users.FirstOrDefault(u => u.Id == model.Id);
            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Email = model.Email;
            existing.Age = model.Age;
            existing.Course = model.Course;
            existing.Password = model.Password;
            existing.ConfirmPassword = model.ConfirmPassword;

            TempData["Success"] = $"User '{model.Name}' updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            var user = DataStore.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                DataStore.Users.Remove(user);
                TempData["Success"] = $"User '{user.Name}' deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
