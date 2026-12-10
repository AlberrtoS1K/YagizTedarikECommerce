using System;
using System.Reflection.Metadata.Ecma335;
using CafeSalvador.MVC.Models;
using CafeSalvador.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminProductsController: Controller
{
    private readonly IProductApiService productApiService;

    public AdminProductsController(IProductApiService productApiService)
    {
        this.productApiService = productApiService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await productApiService.GetAllAsync(
            new ProductQueryViewModel()
        );

        return View(products);
    }

}
