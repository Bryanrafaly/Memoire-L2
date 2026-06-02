using System.Security.Claims;
using CivicGuide.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicGuide.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminUsersController(IUserStore userStore) : Controller
{
    private static readonly IReadOnlyList<string> Roles = ["Citoyen", "Agent", "Admin"];

    public IActionResult Index()
    {
        ViewBag.Roles = Roles;
        return View(userStore.GetUsers());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateRole(Guid id, string role)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(currentUserId, out var authenticatedUserId) &&
            authenticatedUserId == id &&
            role != "Admin")
        {
            TempData["UserAdminMessage"] = "Vous ne pouvez pas retirer votre propre role Admin.";
            return RedirectToAction(nameof(Index));
        }

        if (!Roles.Contains(role) || !userStore.UpdateRole(id, role))
        {
            TempData["UserAdminMessage"] = "Impossible de mettre a jour le role demande.";
            return RedirectToAction(nameof(Index));
        }

        TempData["UserAdminMessage"] = "Role utilisateur mis a jour.";
        return RedirectToAction(nameof(Index));
    }
}
