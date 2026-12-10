
using System;
using System.Reflection.Metadata.Ecma335;
using CafeSalvador.MVC.Models;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var token = await authApiService.LoginAsync(model);

        if (string.IsNullOrWhiteSpace(token))
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        var isAdmin = await authApiService.IsAdminAsync(token);

        var claims = new List<Claim>
        {
             new Claim(ClaimTypes.Name, model.Email.Trim()),
             new Claim(ClaimTypes.Role, isAdmin ? "Admin" : "Customer")
         };

        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity(claims, scheme);

        var properties = new AuthenticationProperties();
        properties.StoreTokens(new[]
        {
        new AuthenticationToken { Name = "access_token", Value = token }
    });

        await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity), properties);

        return RedirectToAction("Index", "Products");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }
}


