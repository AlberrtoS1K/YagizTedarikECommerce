using System;
using CafeSalvador.MVC.Models;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
namespace CafeSalvador.MVC.Services;

public class AuthApiService : IAuthApiService
{
    private readonly HttpClient httpClient;

    public AuthApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<string?> LoginAsync(LoginViewModel model)
    {
        using var response = await httpClient.PostAsJsonAsync("api/auth/login", model);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result?.AccessToken ?? throw new InvalidOperationException("API giris cevabinda token bulunamadi.");
    }

    private class LoginResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }
    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        using var response = await httpClient.PostAsJsonAsync("api/auth/register",
        new
        {
            Email = model.Email,
            Password = model.Password
        }
        );
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return false;
        }
        response.EnsureSuccessStatusCode();
        return true;
    }
}
