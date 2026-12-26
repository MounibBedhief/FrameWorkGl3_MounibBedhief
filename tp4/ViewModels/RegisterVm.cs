using System.ComponentModel.DataAnnotations;
namespace CinemaApp.ViewModels;
public sealed class RegisterVm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(100)] public string City { get; set; } = "";
    [Required, DataType(DataType.Password), MinLength(8)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
}
