using YagizTedarik.MVC.Models;
using YagizTedarik.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace YagizTedarik.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductApiService productApiService;
        private readonly ICategoryApiService categoryApiService;
        private readonly ICartApiService cartApiService;

        public ProductsController(IProductApiService productApiService, ICategoryApiService categoryApiService, ICartApiService cartApiService)
        {
            this.productApiService = productApiService;
            this.categoryApiService = categoryApiService;
            this.cartApiService = cartApiService;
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
        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id)
        {
            var success = await cartApiService.AddItemAsync(id, 1);
            if (success)
                TempData["CartSuccess"] = "Urun sepete eklendi.";
            else
                TempData["CartError"] = "Urun sepete eklenemedi.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}


