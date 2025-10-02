using Microsoft.AspNetCore.Mvc;
using dotnet_mvc_expense_tracker.Models;

namespace dotnet_mvc_expense_tracker.Controllers
{
    public class CategoryController : Controller
    {
        // Simulasi database sementara
        public static List<Category> Categories = new();

        public IActionResult Index() => View(Categories);

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Category model)
        {
            model.Id = Categories.Count + 1;
            Categories.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = Categories.FirstOrDefault(c => c.Id == id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Category model)
        {
            var data = Categories.FirstOrDefault(c => c.Id == model.Id);
            if (data != null)
            {
                data.Type = model.Type;
                data.Name = model.Name;
                data.Description = model.Description;
                data.Status = model.Status;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var data = Categories.FirstOrDefault(c => c.Id == id);
            return View(data);
        }

        public IActionResult Delete(int id)
        {
            var data = Categories.FirstOrDefault(c => c.Id == id);
            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = Categories.FirstOrDefault(c => c.Id == id);
            if (data != null) Categories.Remove(data);
            return RedirectToAction("Index");
        }
    }
}