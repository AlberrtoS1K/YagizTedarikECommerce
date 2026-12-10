using System.ComponentModel.DataAnnotations;

namespace CafeSalvador.MVC.Models;

public class CategoryManageViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}