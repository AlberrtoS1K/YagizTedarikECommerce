using System;
using YagizTedarik.MVC.Models;

namespace YagizTedarik.MVC.Services;

public interface IAuthApiService
{
    Task<bool> RegisterAsync(RegisterViewModel model);
    Task<string?> LoginAsync(LoginViewModel model);
    Task<bool> IsAdminAsync(string token);
}
