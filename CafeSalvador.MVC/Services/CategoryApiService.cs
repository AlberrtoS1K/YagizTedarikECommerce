using System.Net;
using System.Net.Http.Headers;
using CafeSalvador.MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CafeSalvador.MVC.Services;

public class CategoryApiService : ICategoryApiService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CategoryApiService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<CategoryViewModel>> GetAllAsync()
    {
        return await _httpClient
            .GetFromJsonAsync<List<CategoryViewModel>>("api/categories")
            ?? new List<CategoryViewModel>();
    }

    public async Task<CategoryManageViewModel?> GetByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync(
            $"api/categories/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<CategoryManageViewModel>();
    }

    public async Task<bool> CreateAsync(CategoryManageViewModel model)
    {
        return await SendAuthorizedAsync(
            HttpMethod.Post, "api/categories", model);
    }

    public async Task<bool> UpdateAsync(CategoryManageViewModel model)
    {
        return await SendAuthorizedAsync(
            HttpMethod.Put, $"api/categories/{model.Id}", model);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await SendAuthorizedAsync(
            HttpMethod.Delete, $"api/categories/{id}");
    }

    private async Task<bool> SendAuthorizedAsync(
        HttpMethod method, string url, object? model = null)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(method, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        if (model is not null)
            request.Content = JsonContent.Create(model);

        using var response = await _httpClient.SendAsync(request);

        return response.IsSuccessStatusCode;
    }
}