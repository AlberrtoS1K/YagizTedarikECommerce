using System;
using CafeSalvador.MVC.Models;

namespace CafeSalvador.MVC.Services;

public interface ICartApiService
{
    Task<bool> AddItemAsync(int productId, int quantity);
    Task<List<CartItemViewModel>> GetItemsAsync();
    Task<bool> UpdateItemAsync(int productId, int quantity);
    Task<bool> RemoveItemAsync(int productId);
    Task<bool> CreateOrderAsync();
    Task<List<OrderViewModel>> GetMyOrdersAsync();
}
