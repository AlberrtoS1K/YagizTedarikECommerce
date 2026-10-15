using System;

namespace CafeSalvador.MVC.Models;

public class ProductQueryViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
