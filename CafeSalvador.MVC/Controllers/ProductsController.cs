using CafeSalvador.MVC.Models;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductApiService productApiService;
        private readonly ICategoryApiService categoryApiService;

        public ProductsController(IProductApiService productApiService, ICategoryApiService categoryApiService)
        {
            this.productApiService = productApiService;
            this.categoryApiService = categoryApiService;
        }


        public async Task<IActionResult> Index([FromQuery] ProductQueryViewModel query)
        {
            if (query.CategoryId.HasValue && query.CategoryId.Value <= 0)
            {
                ModelState.AddModelError("Query.CategoryId", "Kategori ID'si pozitif olmalidir");
            }
            if ((query.MinPrice.HasValue && query.MinPrice.Value < 0) || (query.MaxPrice.HasValue && query.MaxPrice.Value < 0))
            {
                ModelState.AddModelError(string.Empty, "Fiyat filtreleri negatif olamaz");
            }
            if (query.MinPrice.HasValue && query.MaxPrice.HasValue && query.MinPrice.Value > query.MaxPrice.Value)
            {
                ModelState.AddModelError(string.Empty, "Minimum fiyat maksimumdan buyuk olamaz.");
            }


            var model = new ProductListViewVmodel
            {
                Query = query,
                Categories = await categoryApiService.GetAllAsync()
            };
            if (ModelState.IsValid)
            {
                model.Products = await productApiService.GetAllAsync(query);
            }
            return View(model);

        }
        public async Task<IActionResult> Details(int id)
        {
            var product = await productApiService.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
