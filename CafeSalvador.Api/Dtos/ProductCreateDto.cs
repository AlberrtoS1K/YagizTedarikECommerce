using System;
using CafeSalvador.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.Api.Dtos;

public class ProductCreateDto
{
    public string Name { get; set; } = null!;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; } = null!;
    public int StockQuantity { get; set; }
    public string ImageUrl { get; set; } = null!;

    
    

}
