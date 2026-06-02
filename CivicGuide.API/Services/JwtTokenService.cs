using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CivicGuide.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace CivicGuide.API.Services;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public AuthTokenResponse CreateToken(AppUser user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "FaniloGov";
        var audience = configuration["Jwt:Audience"] ?? "FaniloGov.Api";
        var secret = configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
        {
            throw new InvalidOperationException("La configuration Jwt:Key doit contenir au moins 32 caracteres.");
        }

        var expiresAt = DateTime.UtcNow.AddMinutes(configuration.GetValue("Jwt:ExpiresMinutes", 60));
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Name, user.FullName),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        if (!string.IsNullOrWhiteSpace(user.Commune))
        {
            claims.Add(new("Commune", user.Commune));
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthTokenResponse(
            "Bearer",
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt,
            new AuthUserResponse(user.Id, user.FullName, user.Email, user.Role, user.Commune));
    }
}
