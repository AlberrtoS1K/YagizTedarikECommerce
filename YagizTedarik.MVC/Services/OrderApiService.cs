using System.Net.Http.Headers;
using YagizTedarik.MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace YagizTedarik.MVC.Services;

public class OrderApiService : IOrderApiService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public OrderApiService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<AdminOrderViewModel>> GetAllOrdersAsync()
    {
        var context = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "Kullanıcı oturumuna erişilemedi.");

        var token = await context.GetTokenAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            "access_token");

        if (string.IsNullOrWhiteSpace(token))
            throw new UnauthorizedAccessException(
                "Access token bulunamadı.");

        using var request = new HttpRequestMessage(
            HttpMethod.Get, "api/orders/admin");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<AdminOrderViewModel>>() ?? new();
    }
}