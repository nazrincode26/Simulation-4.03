using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Simulation_4._03.Areas.Admin.ViewModels.Product;
using Simulation_4._03.DAL;
using Simulation_4._03.Models;
using Simulation_4._03.Utitilies;

namespace Simulation_4._03.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products
                .Include(p=>p.Category)
                .ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories=await _db.Categories.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {

            ViewBag.Categories=await _db.Categories.ToListAsync();
            if (productVM.ImageFile != null)
            { ModelState.AddModelError("ImageFile", "Image is required");
                return View(); }
                if(!productVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Add File image");
                return View();
            }
                if (productVM.ImageFile.Length > 2*1024*1024)
                    {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }

                if(!ModelState.IsValid) { return View(); }

            Product product = new Product()
            {
                Name = productVM.Name,
                Description = productVM.Description,
                Price = productVM.Price,
                CategoryId = productVM.CategoryId
            };
            product.ImageUrl = productVM.ImageFile.SaveImage(_env,"images,product");
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));   

        }

    }
}
