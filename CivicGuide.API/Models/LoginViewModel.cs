using System.ComponentModel.DataAnnotations;
namespace CivicGuide.API.Models;
public sealed class LoginViewModel
{
    [Required(ErrorMessage = "L email est requis.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est requis.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}
