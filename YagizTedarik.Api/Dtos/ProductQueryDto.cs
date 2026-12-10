using System;

namespace YagizTedarik.Api.Dtos;

public class ProductQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }


}
