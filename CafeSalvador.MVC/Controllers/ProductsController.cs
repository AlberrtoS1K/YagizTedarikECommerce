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

        public async Task<ActionResult> Index()
        {
            var products = await productApiService.GetAllAsync();
            return View(products);
        }

    }
}
