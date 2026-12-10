using System;
using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public interface IProductApiService
{
    Task<List<ProductViewModel>> GetAllAsync(ProductQueryViewModel querymodel);
    Task<ProductViewModel?> GetByIdAsync(int id);
    Task<bool> CreateAsync(ProductCreateViewModel model);
}
