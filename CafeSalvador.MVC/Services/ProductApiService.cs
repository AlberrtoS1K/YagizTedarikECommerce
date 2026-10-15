using System;
using System.Globalization;
using System.Net;
using CafeSalvador.MVC.Models;
using Microsoft.AspNetCore.WebUtilities;
namespace CafeSalvador.MVC.Services;

public class ProductApiService : IProductApiService
{
    private readonly HttpClient _httpclient;

    public ProductApiService(HttpClient httpclient)
    {
        _httpclient = httpclient;
    }

    public async Task<List<ProductViewModel>> GetAllAsync(ProductQueryViewModel querymodel)
    {

        var parameters = new Dictionary<string, string?>
        {
            ["search"] = querymodel.Search?.Trim(),
            ["categoryId"] = querymodel.CategoryId?.ToString(CultureInfo.InvariantCulture),
            ["minPrice"] = querymodel.MinPrice?.ToString(CultureInfo.InvariantCulture),
            ["maxPrice"] = querymodel.MaxPrice?.ToString(CultureInfo.InvariantCulture)
        };

        var url = QueryHelpers.AddQueryString("api/products", parameters);



        return await _httpclient.GetFromJsonAsync<List<ProductViewModel>>(url) ?? new List<ProductViewModel>();
    }

    public async Task<ProductViewModel?> GetByIdAsync(int id)
    {
        using var response = await _httpclient.GetAsync($"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductViewModel>();
    }
}

