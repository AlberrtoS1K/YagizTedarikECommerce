using System;
using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public interface IProductApiService
{
    Task<List<ProductViewModel>> GetAllAsync();
    Task<ProductViewModel?> GetByIdAsync(int id);
}
