using AppWithValidation.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppWithValidation.Controllers
{
    public class TransactionsController : Controller
    {
        private string CurrentRole => HttpContext.Session.GetString("Role") ?? "Guest";

        public IActionResult Index(string? search, string? category, string? dateFrom, string? dateTo)
        {
            ViewBag.Role = CurrentRole;
            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.DateFrom = dateFrom;
            ViewBag.DateTo = dateTo;
            ViewBag.Categories = Categories.All;

            var txns = DataStore.Transactions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                txns = txns.Where(t => t.Description.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(category))
                txns = txns.Where(t => t.Category == category);

            if (DateTime.TryParse(dateFrom, out var from))
                txns = txns.Where(t => t.Date >= from);

            if (DateTime.TryParse(dateTo, out var to))
                txns = txns.Where(t => t.Date <= to);

            return View(txns.OrderByDescending(t => t.Date).ToList());
        }

        public IActionResult Create()
        {
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            ViewBag.Role = CurrentRole;
            ViewBag.Categories = Categories.All;
            return View(new TransactionModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TransactionModel model)
        {
            ViewBag.Role = CurrentRole;
            ViewBag.Categories = Categories.All;

            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            model.Id = DataStore.NextTxnId();
            DataStore.Transactions.Add(model);
            TempData["Success"] = $"Transaction '{model.TransactionId}' added successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (CurrentRole != "Admin")
                return RedirectToAction("Index");

            var txn = DataStore.Transactions.FirstOrDefault(t => t.Id == id);
            if (txn != null)
            {
                DataStore.Transactions.Remove(txn);
                TempData["Success"] = $"Transaction '{txn.TransactionId}' deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
