using Microsoft.AspNetCore.Mvc;
using dotnet_mvc_expense_tracker.Models;

namespace dotnet_mvc_expense_tracker.Controllers
{
    public class BudgetController : Controller
    {
        private static List<Budget> Budgets = new();

        public IActionResult Index()
        {
            foreach (var b in Budgets)
                b.Category = CategoryController.Categories.FirstOrDefault(c => c.Id == b.CategoryId);
            return View(Budgets);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = CategoryController.Categories;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Budget model)
        {
            model.Id = Budgets.Count + 1;
            Budgets.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = Budgets.FirstOrDefault(b => b.Id == id);
            ViewBag.Categories = CategoryController.Categories;
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Budget model)
        {
            var data = Budgets.FirstOrDefault(b => b.Id == model.Id);
            if (data != null)
            {
                data.CategoryId = model.CategoryId;
                data.Name = model.Name;
                data.Description = model.Description;
                data.TotalBudget = model.TotalBudget;
                data.StartDate = model.StartDate;
                data.EndDate = model.EndDate;
                data.IsRepeat = model.IsRepeat;
                data.Status = model.Status;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var data = Budgets.FirstOrDefault(b => b.Id == id);
            data.Category = CategoryController.Categories.FirstOrDefault(c => c.Id == data.CategoryId);
            return View(data);
        }

        public IActionResult Delete(int id)
        {
            var data = Budgets.FirstOrDefault(b => b.Id == id);
            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = Budgets.FirstOrDefault(b => b.Id == id);
            if (data != null) Budgets.Remove(data);
            return RedirectToAction("Index");
        }
    }
}