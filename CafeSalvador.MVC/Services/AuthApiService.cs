using System;
using CafeSalvador.MVC.Models;
using System.Net;
using System.Net.Http.Json;
namespace CafeSalvador.MVC.Services;

public class AuthApiService : IAuthApiService
{
    private readonly HttpClient httpClient;

    public AuthApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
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
