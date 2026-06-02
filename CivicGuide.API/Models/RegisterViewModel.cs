using System.ComponentModel.DataAnnotations;
namespace CivicGuide.API.Models;
public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Le nom complet est requis.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L email est requis.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est requis.")]
    [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caracteres.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? Commune { get; set; }
}
