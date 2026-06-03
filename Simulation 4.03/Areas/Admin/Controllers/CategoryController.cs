using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_4._03.Areas.Admin.ViewModels.Category;
using Simulation_4._03.DAL;
using Simulation_4._03.Models;

namespace Simulation_4._03.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _db;
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Category> categories = await _db.Categories.ToListAsync();
            return View(categories);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryVM categoryVM)
        {
            if (!ModelState.IsValid)
            { return View(categoryVM); }
            Category category = new Category()
            {
                Name = categoryVM.Name
            };
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? Id)
        {
            Category category = await _db.Categories.FindAsync(Id);
            category.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? Id)
        {
            Category category = await _db.Categories.FindAsync(Id);
            category.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Update(int? Id)
        {
            Category category = await _db.Categories.FindAsync(Id);
            UpdateCategoryVM categoryVM = new UpdateCategoryVM()
            {
                Id = category.Id,
                Name = category.Name,
            };
            return View(categoryVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateCategoryVM updateCategoryVM)
        {
            if (!ModelState.IsValid) { return View(); }
            Category oldCategory = await _db.Categories.FindAsync(updateCategoryVM.Id);
            oldCategory.Name = updateCategoryVM.Name;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
