using System.ComponentModel.DataAnnotations;

namespace CivicGuide.API.Models;

public sealed class AuthRegisterRequest
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Commune { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public sealed class AuthLoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public sealed record AuthUserResponse(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    string? Commune);

public sealed record AuthTokenResponse(
    string TokenType,
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthUserResponse User);

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class ResetPasswordRequest
{
    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class UpdateUserRoleRequest
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
