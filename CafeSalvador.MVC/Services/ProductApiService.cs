using System;
using System.Net;
using CafeSalvador.MVC.Models;
namespace CafeSalvador.MVC.Services;

public class ProductApiService : IProductApiService
{
    private readonly HttpClient _httpclient;

    public ProductApiService(HttpClient httpclient)
    {
        _httpclient = httpclient;
    }

    public async Task<List<ProductViewModel>> GetAllAsync()
    {
        return await _httpclient.GetFromJsonAsync<List<ProductViewModel>>("api/products") ?? new List<ProductViewModel>();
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

