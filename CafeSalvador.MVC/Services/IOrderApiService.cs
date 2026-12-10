using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public interface IOrderApiService
{
    Task<List<AdminOrderViewModel>> GetAllOrdersAsync();
}