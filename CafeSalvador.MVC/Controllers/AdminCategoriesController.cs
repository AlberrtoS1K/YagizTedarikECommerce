using CafeSalvador.MVC.Models;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminCategoriesController : Controller
{
    private readonly ICategoryApiService categoryApiService;

    public AdminCategoriesController(
        ICategoryApiService categoryApiService)
    {
        this.categoryApiService = categoryApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await categoryApiService.GetAllAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryManageViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryManageViewModel model)
    {
        if (ModelState.IsValid)
        {
            var success = await categoryApiService.CreateAsync(model);

            if (success)
            {
                TempData["Success"] = "Kategori başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty,
                "Kategori eklenemedi.");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await categoryApiService.GetByIdAsync(id);

        if (category is null)
            return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryManageViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            var success = await categoryApiService.UpdateAsync(model);

            if (success)
            {
                TempData["Success"] = "Kategori başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty,
                "Kategori güncellenemedi.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await categoryApiService.DeleteAsync(id);

        if (success)
        {
            TempData["Success"] = "Kategori başarıyla silindi.";
        }
        else
        {
            TempData["Error"] =
                "Kategori silinemedi. Kategoriye bağlı ürünler olabilir.";
        }

        return RedirectToAction(nameof(Index));
    }
}