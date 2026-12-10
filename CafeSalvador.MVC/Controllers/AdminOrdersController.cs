using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminOrdersController : Controller
{
    private readonly IOrderApiService orderApiService;

    public AdminOrdersController(IOrderApiService orderApiService)
    {
        this.orderApiService = orderApiService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await orderApiService.GetAllOrdersAsync();

        return View(orders);
    }
}