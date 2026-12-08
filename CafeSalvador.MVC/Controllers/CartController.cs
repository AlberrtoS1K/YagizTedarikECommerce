using System;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ICartApiService cartApiService;

    public CartController(ICartApiService cartApiService)
    {
        this.cartApiService = cartApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await cartApiService.GetItemsAsync();
        return View(items);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateItem(int productId, int quantity)
    {
        if (quantity < 1)
        {
            TempData["CartError"] = "Adet en az 1 olmalıdır.";
        }
        else if (!await cartApiService.UpdateItemAsync(productId, quantity))
        {
            TempData["CartError"] = "Adet güncellenemedi. Stok miktarını kontrol et.";
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        if (!await cartApiService.RemoveItemAsync(productId))
            TempData["CartError"] = "Ürün sepetten kaldırılamadı.";

        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout()
    {
        if (await cartApiService.CreateOrderAsync())
            TempData["OrderSuccess"] = "Siparişin oluşturuldu.";
        else
            TempData["CartError"] = "Sipariş oluşturulamadı.";

        return RedirectToAction(nameof(Index));
    }


}
