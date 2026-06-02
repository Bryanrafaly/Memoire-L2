using System.ComponentModel.DataAnnotations;
namespace CivicGuide.API.Models;
public sealed record UpdateProfileRequest(
    [Required] string FullName,
    string? Commune);
