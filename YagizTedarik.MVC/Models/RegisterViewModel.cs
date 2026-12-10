using System;
using System.ComponentModel.DataAnnotations;
namespace YagizTedarik.MVC.Models;

public class RegisterViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Sifreler eslestirelmiyor")]
    public string ConfirmPassword { get; set; } = null!;

}
