using YagizTedarik.MVC.Models;

namespace YagizTedarik.MVC.Services;

public interface IOrderApiService
{
    Task<List<AdminOrderViewModel>> GetAllOrdersAsync();
}