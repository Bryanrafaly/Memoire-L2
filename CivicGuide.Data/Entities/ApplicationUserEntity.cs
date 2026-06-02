namespace CivicGuide.Data.Entities;

public sealed class ApplicationUserEntity
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Citoyen";
    public string? Commune { get; set; }
    public DateTime CreatedAt { get; set; }
}
