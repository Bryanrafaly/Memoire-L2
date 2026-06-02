using System.ComponentModel.DataAnnotations;
namespace CivicGuide.API.Models;
public sealed record UpdateRoleRequest(
    [Required] string Role);
