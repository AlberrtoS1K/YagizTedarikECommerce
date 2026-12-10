using System.Data;
using System.Security.Claims;
using YagizTedarik.Api.Models;
using YagizTedarik.Api.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace YagizTedarik.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext db;

    public OrdersController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        await using var transaction =
            await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var cartItems = await db.CartItems
            .Include(item => item.Product)
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.ProductId)
            .ToListAsync();

        if (cartItems.Count == 0)
            return BadRequest("Sepetin boş.");

        foreach (var item in cartItems)
        {
            if (item.Quantity < 1 || item.Quantity > item.Product.StockQuantity)
                return BadRequest($"{item.Product.Name} için adet geçersiz veya stok yetersiz.");
        }

        var order = new Order { UserId = userId };

        foreach (var item in cartItems)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity
            });

            item.Product.StockQuantity -= item.Quantity;
        }

        db.Orders.Add(order);
        db.CartItems.RemoveRange(cartItems);

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(new
        {
            orderId = order.Id,
            total = order.Items.Sum(item => item.UnitPrice * item.Quantity)
        });
    }
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var orders = await db.Orders
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAtUtc)
            .Select(order => new
            {
                orderId = order.Id,
                order.CreatedAtUtc,
                total = order.Items.Sum(item => item.UnitPrice * item.Quantity),
                items = order.Items.Select(item => new
                {
                    item.ProductId,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice,
                    lineTotal = item.UnitPrice * item.Quantity
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await db.Orders
            .OrderByDescending(order => order.CreatedAtUtc)
            .Select(order => new
            {
                orderId = order.Id,
                order.UserId,
                order.CreatedAtUtc,
                total = order.Items.Sum(item =>
                    item.UnitPrice * item.Quantity),

                items = order.Items.Select(item => new
                {
                    item.ProductId,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice,
                    lineTotal = item.UnitPrice * item.Quantity
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }
}