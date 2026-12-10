using System.ComponentModel.DataAnnotations;

namespace YagizTedarik.Api.Dtos.Cart;

public class UpdateCartItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Adet en az 1 olmalıdır.")]
    public int Quantity { get; set; }
}