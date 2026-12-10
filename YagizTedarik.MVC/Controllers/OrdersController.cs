using YagizTedarik.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YagizTedarik.MVC.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ICartApiService cartApiService;

    public OrdersController(ICartApiService cartApiService)
    {
        this.cartApiService = cartApiService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await cartApiService.GetMyOrdersAsync();
        return View(orders);
    }
}