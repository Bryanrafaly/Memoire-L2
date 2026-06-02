using System.Collections.Concurrent;
using System.Security.Cryptography;
using CivicGuide.API.Models;

namespace CivicGuide.API.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, AppUser> _users = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryUserStore()
    {
        var demoAdmin = new AppUser(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "Administrateur FaniloGov",
            "admin@fanilogov.mg",
            HashPassword("Admin123!"),
            "Admin",
            "Antananarivo Renivohitra",
            DateTime.UtcNow);

        _users.TryAdd(demoAdmin.Email, demoAdmin);
    }

    public AppUser? FindByEmail(string email)
    {
        var normalizedEmail = NormalizeEmail(email);
        return _users.GetValueOrDefault(normalizedEmail);
    }

    public IReadOnlyList<AppUser> GetUsers() =>
        _users.Values
            .OrderBy(user => user.Role)
            .ThenBy(user => user.FullName)
            .ToList();

    public AppUser? FindById(Guid id) =>
        _users.Values.FirstOrDefault(user => user.Id == id);

    public AppUser Create(string fullName, string email, string password, string? commune)
    {
        var normalizedEmail = NormalizeEmail(email);

        if (_users.ContainsKey(normalizedEmail))
        {
            throw new InvalidOperationException("Un compte existe deja avec cette adresse email.");
        }

        var user = new AppUser(
            Guid.NewGuid(),
            fullName.Trim(),
            normalizedEmail,
            HashPassword(password),
            "Citoyen",
            string.IsNullOrWhiteSpace(commune) ? null : commune.Trim(),
            DateTime.UtcNow);

        if (!_users.TryAdd(normalizedEmail, user))
        {
            throw new InvalidOperationException("Un compte existe deja avec cette adresse email.");
        }

        return user;
    }

    public bool UpdateProfile(Guid id, string fullName, string? commune)
    {
        var existing = FindById(id);
        if (existing is null) return false;
        var updated = existing with { FullName = fullName.Trim(), Commune = string.IsNullOrWhiteSpace(commune) ? null : commune.Trim() };
        return _users.TryUpdate(existing.Email, updated, existing);
    }

    public bool UpdateRole(Guid id, string role)
    {
        if (!IsKnownRole(role))
        {
            return false;
        }

        var existing = FindById(id);

        if (existing is null)
        {
            return false;
        }

        var updated = existing with { Role = role };
        return _users.TryUpdate(existing.Email, updated, existing);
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
