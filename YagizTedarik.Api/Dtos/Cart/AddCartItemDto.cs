using System.ComponentModel.DataAnnotations;

namespace YagizTedarik.Api.Dtos.Cart;

public class AddCartItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}