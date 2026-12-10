using System;
using System.Reflection.Metadata.Ecma335;
using YagizTedarik.MVC.Models;
using YagizTedarik.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YagizTedarik.MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminProductsController : Controller
{
    private readonly IProductApiService productApiService;
    private readonly ICategoryApiService categoryApiService;

    public AdminProductsController(IProductApiService productApiService, ICategoryApiService categoryApiService)
    {
        this.productApiService = productApiService;
        this.categoryApiService = categoryApiService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await productApiService.GetAllAsync(
            new ProductQueryViewModel()
        );

        return View(products);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await categoryApiService.GetAllAsync();

        return View(new ProductCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            var success = await productApiService.CreateAsync(model);

            if (success)
            {
                TempData["Success"] = "Ürün başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Ürün eklenemedi.");
        }

        ViewBag.Categories = await categoryApiService.GetAllAsync();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await productApiService.GetByIdAsync(id);

        if (product is null)
            return NotFound();

        var model = new ProductUpdateViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            ImageUrl = product.ImageUrl
        };

        ViewBag.Categories = await categoryApiService.GetAllAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductUpdateViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            var success = await productApiService.UpdateAsync(model);

            if (success)
            {
                TempData["Success"] = "Ürün başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty,
                "Ürün güncellenemedi.");
        }

        ViewBag.Categories = await categoryApiService.GetAllAsync();

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await productApiService.DeleteAsync(id);

        if (success)
        {
            TempData["Success"] = "Ürün başarıyla silindi.";
        }
        else
        {
            TempData["Error"] = "Ürün silinemedi.";
        }

        return RedirectToAction(nameof(Index));
    }

}
