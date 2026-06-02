using CivicGuide.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicGuide.Web.Controllers;

[Authorize]
public sealed class ServicesController(ICivicGuideRepository repository) : Controller
{
    public IActionResult Index()
    {
        return View(repository.GetOffices());
    }
}
