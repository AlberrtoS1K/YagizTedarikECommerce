using System;

namespace CafeSalvador.Api.Models;

public class Category
{
    public string Name { get; set; } = null!;
    public int Id { get; set; }
    public string Description { get; set; } = null!;

    public List<Product> Products { get; set; } = new List<Product>();
    
}
