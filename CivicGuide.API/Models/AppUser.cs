namespace CivicGuide.API.Models;

public sealed record AppUser(
    Guid Id,
    string FullName,
    string Email,
    string PasswordHash,
    string Role,
    string? Commune,
    DateTime CreatedAt);
