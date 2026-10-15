using System;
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
}
