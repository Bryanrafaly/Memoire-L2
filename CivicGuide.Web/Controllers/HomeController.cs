using CivicGuide.Web.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CivicGuide.API.Models;
using CivicGuide.API.Services;

namespace CivicGuide.Web.Controllers;

public sealed class HomeController(ICivicGuideRepository repository) : Controller
{
    public IActionResult Index()
    {
        var procedures = repository.GetProcedures();
        var offices = repository.GetOffices();
        var updates = repository.GetUpdates();

        return View(new HomeViewModel(
            procedures.Take(3).ToList(),
            offices.Take(3).ToList(),
            updates,
            procedures.Count,
            offices.Count));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize]
    public IActionResult Dashboard()
    {
        return View(repository.GetDashboard());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
