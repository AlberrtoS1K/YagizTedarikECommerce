using System;
using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public interface ICategoryApiService
{
    Task<List<CategoryViewModel>> GetAllAsync();
}
