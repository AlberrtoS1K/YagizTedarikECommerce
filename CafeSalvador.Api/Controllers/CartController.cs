using System.Security.Claims;
using CafeSalvador.Api.Dtos.Cart;
using CafeSalvador.Api.Models;
using CafeSalvador.Api.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeSalvador.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext db;

    public CartController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var product = await db.Products.FindAsync(dto.ProductId);
        if (product is null) return NotFound("Ürün bulunamadı.");

        var item = await db.CartItems.FirstOrDefaultAsync(x =>
            x.UserId == userId && x.ProductId == dto.ProductId);

        var currentQuantity = item?.Quantity ?? 0;
        if (dto.Quantity > product.StockQuantity - currentQuantity)
            return BadRequest("Sepetteki toplam adet stok miktarını aşamaz.");

        if (item is null)
        {
            item = new CartItem
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            db.CartItems.Add(item);
        }
        else
        {
            item.Quantity += dto.Quantity;
        }

        await db.SaveChangesAsync();
        return Ok(new { item.ProductId, item.Quantity });
    }
    [HttpGet("items")]
    public async Task<IActionResult> GetItems()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var items = await db.CartItems
            .Where(item => item.UserId == userId)
            .Select(item => new
            {
                item.ProductId,
                Name = item.Product.Name,
                UnitPrice = item.Product.Price,
                item.Quantity,
                LineTotal = item.Product.Price * item.Quantity
            })
            .ToListAsync();

        return Ok(items);
    }
    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> UpdateItem(int productId, UpdateCartItemDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        var item = await db.CartItems
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);

        if (item is null)
            return NotFound("Ürün sepetinde bulunamadı.");

        if (dto.Quantity > item.Product.StockQuantity)
            return BadRequest("İstenen adet stok miktarını aşamaz.");

        item.Quantity = dto.Quantity;
        await db.SaveChangesAsync();

        return NoContent();
    }
    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Unauthorized();
        }
        var item = await db.CartItems.FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);
        if (item is null)
        {
            return NotFound("Urun sepette bulunamadi.");
        }
        db.CartItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }

}