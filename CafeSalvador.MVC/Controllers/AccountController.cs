
using System;
using System.Reflection.Metadata.Ecma335;
using CafeSalvador.MVC.Models;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers;

public class AccountController : Controller

{
    private readonly IAuthApiService authApiService;
    public AccountController(IAuthApiService authApiService)
    {
        this.authApiService = authApiService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        var model = new RegisterViewModel();
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var success = await authApiService.RegisterAsync(model);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Kayit olusturulamadi. E-posta adresini ve sifre kurallarini kontrol et.");
            return View(model);
        }
        TempData["SuccessMessage"] = "Kaydın başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Register));
    }

}

