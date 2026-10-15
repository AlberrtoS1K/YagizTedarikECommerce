using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductApiService productApiService;

        public ProductsController(IProductApiService productApiService)
        {
            this.productApiService = productApiService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await productApiService.GetAllAsync();
            return View(products);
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
