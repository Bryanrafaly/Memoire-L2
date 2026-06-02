using System.Security.Cryptography;
using CivicGuide.Data;
using CivicGuide.Data.Entities;
using CivicGuide.API.Models;

namespace CivicGuide.API.Services;

public sealed class EfUserStore(FaniloGovDbContext context) : IUserStore
{
    public IReadOnlyList<AppUser> GetUsers() =>
        context.Users
            .OrderBy(user => user.Role)
            .ThenBy(user => user.FullName)
            .ToList()
            .Select(MapUser)
            .ToList();

    public AppUser? FindByEmail(string email)
    {
        var normalizedEmail = NormalizeEmail(email);
        var user = context.Users.FirstOrDefault(user => user.Email == normalizedEmail);

        return user is null ? null : MapUser(user);
    }

    public AppUser? FindById(Guid id)
    {
        var user = context.Users.FirstOrDefault(user => user.Id == id);

        return user is null ? null : MapUser(user);
    }

    public AppUser Create(string fullName, string email, string password, string? commune)
    {
        var normalizedEmail = NormalizeEmail(email);

        if (context.Users.Any(user => user.Email == normalizedEmail))
        {
            throw new InvalidOperationException("Un compte existe deja avec cette adresse email.");
        }

        var entity = new ApplicationUserEntity
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = HashPassword(password),
            Role = context.Users.Any() ? "Citoyen" : "Admin",
            Commune = string.IsNullOrWhiteSpace(commune) ? null : commune.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(entity);
        context.SaveChanges();

        return MapUser(entity);
    }

    public bool UpdateProfile(Guid id, string fullName, string? commune)
    {
        var user = context.Users.FirstOrDefault(user => user.Id == id);
        if (user is null) return false;
        user.FullName = fullName.Trim();
        user.Commune = string.IsNullOrWhiteSpace(commune) ? null : commune.Trim();
        context.SaveChanges();
        return true;
    }

    public bool UpdateRole(Guid id, string role)
    {
        if (!IsKnownRole(role))
        {
            return false;
        }

        var user = context.Users.FirstOrDefault(user => user.Id == id);

        if (user is null)
        {
            return false;
        }

        user.Role = role;
        context.SaveChanges();
        return true;
    }

    public bool ValidatePassword(AppUser user, string password)
    {
        var parts = user.PasswordHash.Split('.', 3);

        if (parts.Length != 3 ||
            !int.TryParse(parts[0], out var iterations))
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[1]);
        var expectedHash = Convert.FromBase64String(parts[2]);
        var actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expectedHash.Length);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static AppUser MapUser(ApplicationUserEntity user) =>
        new(user.Id, user.FullName, user.Email, user.PasswordHash, user.Role, user.Commune, user.CreatedAt);

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static bool IsKnownRole(string role) =>
        role is "Citoyen" or "Agent" or "Admin";

    private static string HashPassword(string password)
    {
        const int iterations = 100_000;
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            32);

        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
