using Microsoft.EntityFrameworkCore;

namespace CafeSalvador.Api.Models;

[Index(nameof(UserId), nameof(ProductId), IsUnique = true)]
public class CartItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; } = 1;
}