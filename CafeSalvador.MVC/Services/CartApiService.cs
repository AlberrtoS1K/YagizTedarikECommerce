using System;
using System.Net.Http.Headers;
using CafeSalvador.MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CafeSalvador.MVC.Services;

public class CartApiService : ICartApiService
{
    private readonly HttpClient httpClient;
    private readonly IHttpContextAccessor httpContextAccessor;

    public CartApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        this.httpClient = httpClient;
        this.httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> AddItemAsync(int productId, int quantity)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return false;

        var token = await context.GetTokenAsync(CookieAuthenticationDefaults.AuthenticationScheme, "access_token");
        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/cart/items");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(new { productId, quantity });

        using var response = await httpClient.SendAsync(request);
        return response.IsSuccessStatusCode;


    }
    public async Task<List<CartItemViewModel>> GetItemsAsync()
    {
        var context = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("Kullanıcı oturumuna erişilemedi.");

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/cart/items");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<CartItemViewModel>>() ?? [];
    }
    public async Task<bool> UpdateItemAsync(int productId, int quantity)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(HttpMethod.Put, $"api/cart/items/{productId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(new { quantity });

        using var response = await httpClient.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
    public async Task<bool> RemoveItemAsync(int productId)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(
            HttpMethod.Delete, $"api/cart/items/{productId}");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
    public async Task<bool> CreateOrderAsync()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return false;

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        if (string.IsNullOrWhiteSpace(token)) return false;

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
    public async Task<List<OrderViewModel>> GetMyOrdersAsync()
    {
        var context = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("Kullanıcı oturumuna erişilemedi.");

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<OrderViewModel>>() ?? [];
    }
}
