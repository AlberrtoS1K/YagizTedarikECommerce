using System;

namespace YagizTedarik.MVC.Models;

public class ProductViewModel
{
    public string Name { get; set; } = null!;
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; } = null!;
    public int StockQuantity { get; set; }
    public string ImageUrl { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
