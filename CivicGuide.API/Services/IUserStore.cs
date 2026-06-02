using CivicGuide.API.Models;

namespace CivicGuide.API.Services;

public interface IUserStore
{
    IReadOnlyList<AppUser> GetUsers();
    AppUser? FindByEmail(string email);
    AppUser? FindById(Guid id);
    AppUser Create(string fullName, string email, string password, string? commune);
    bool UpdateRole(Guid id, string role);
    bool ValidatePassword(AppUser user, string password);
    bool UpdateProfile(Guid id, string fullName, string? commune);
}
