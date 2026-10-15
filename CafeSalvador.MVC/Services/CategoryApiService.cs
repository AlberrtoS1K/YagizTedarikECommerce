using System;
using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public class CategoryApiService : ICategoryApiService
{
    private readonly HttpClient _httpClient;

    public CategoryApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoryViewModel>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CategoryViewModel>>("api/categories") ?? new List<CategoryViewModel>();
    }
}
