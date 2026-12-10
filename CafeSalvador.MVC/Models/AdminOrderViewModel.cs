namespace CafeSalvador.MVC.Models;

public class AdminOrderViewModel
{
    public int OrderId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public decimal Total { get; set; }

    public List<OrderItemViewModel> Items { get; set; } = new();
}