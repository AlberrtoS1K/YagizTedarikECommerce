using System;
using YagizTedarik.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YagizTedarik.MVC.Controllers;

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
    public async Task<IActionResult> Checkout(bool demoPaymentConfirmed)
    {
        if (!demoPaymentConfirmed)
        {
            TempData["CartError"] = "Demo ödemeyi onaylamalısınız.";
            return RedirectToAction(nameof(Payment));
        }

        if (await cartApiService.CreateOrderAsync())
            TempData["OrderSuccess"] = "Demo ödeme tamamlandı. Siparişin oluşturuldu.";
        else
            TempData["CartError"] = "Sipariş oluşturulamadı.";

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Payment()
    {
        var items = await cartApiService.GetItemsAsync();

        if (items.Count == 0)
            return RedirectToAction(nameof(Index));

        return View(items);
    }

}
