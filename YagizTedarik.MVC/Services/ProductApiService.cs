using System;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using YagizTedarik.MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.WebUtilities;
namespace YagizTedarik.MVC.Services;

public class ProductApiService(
    HttpClient httpclient,
    IHttpContextAccessor httpContextAccessor) : IProductApiService
{
    private readonly HttpClient _httpclient = httpclient;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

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
    public async Task<bool> CreateAsync(ProductCreateViewModel model)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "api/products");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(model);

        using var response = await _httpclient.SendAsync(request);

        return response.IsSuccessStatusCode;
    }
    public async Task<bool> UpdateAsync(ProductUpdateViewModel model)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(
            HttpMethod.Put, $"api/products/{model.Id}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(model);

        using var response = await _httpclient.SendAsync(request);

        return response.IsSuccessStatusCode;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var context = _httpContextAccessor.HttpContext;

        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(
            HttpMethod.Delete, $"api/products/{id}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpclient.SendAsync(request);

        return response.IsSuccessStatusCode;
    }
}


