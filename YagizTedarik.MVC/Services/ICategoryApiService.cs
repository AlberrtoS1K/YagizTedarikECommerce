using YagizTedarik.MVC.Models;

namespace YagizTedarik.MVC.Services;

public interface ICategoryApiService
{
    Task<List<CategoryViewModel>> GetAllAsync();

    Task<CategoryManageViewModel?> GetByIdAsync(int id);

    Task<bool> CreateAsync(CategoryManageViewModel model);

    Task<bool> UpdateAsync(CategoryManageViewModel model);

    Task<bool> DeleteAsync(int id);
}