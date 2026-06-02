using CivicGuide.Data;
using CivicGuide.API.Models;
using CivicGuide.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicGuide.Web.Controllers;

[Authorize]
public sealed class ProceduresController(ICivicGuideRepository repository) : Controller
{
    public IActionResult Index(
        string? q,
        ProcedureCategory? category,
        string? commune,
        ProcedureCostFilter cost = ProcedureCostFilter.All,
        ProcedureSearchSort sort = ProcedureSearchSort.Popularity)
    {
        var criteria = new ProcedureSearchCriteria(q, category, commune, cost, sort);
        var communes = repository.GetOffices()
            .Select(office => office.City)
            .Where(city => !string.IsNullOrWhiteSpace(city))
            .Distinct()
            .OrderBy(city => city)
            .ToList();

        var model = new ProcedureSearchViewModel(
            q,
            category,
            commune,
            cost,
            sort,
            repository.SearchProcedures(criteria),
            Enum.GetValues<ProcedureCategory>(),
            communes);

        return View(model);
    }

    [HttpGet]
    public IActionResult Suggest(string? q)
    {
        var query = q?.Trim();

        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
        {
            return Json(Array.Empty<ProcedureSuggestion>());
        }

        var procedures = repository.SearchProcedures(new ProcedureSearchCriteria(
                query,
                Sort: ProcedureSearchSort.Relevance))
            .Take(6)
            .Select(procedure => new ProcedureSuggestion(
                procedure.Title,
                procedure.Category.ToString(),
                procedure.Slug,
                "Demarche"));

        var tags = repository.GetProcedures()
            .SelectMany(procedure => procedure.Tags)
            .Where(tag => tag.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(tag => tag)
            .Take(4)
            .Select(tag => new ProcedureSuggestion(tag, null, null, "Mot-cle"));

        return Json(procedures.Concat(tags).Take(8));
    }

    public IActionResult Details(string slug)
    {
        var procedure = repository.GetProcedureBySlug(slug);

        if (procedure is null)
        {
            return NotFound();
        }

        var related = repository
            .SearchProcedures(new ProcedureSearchCriteria(Category: procedure.Category))
            .Where(item => item.Id != procedure.Id)
            .Take(3)
            .ToList();

        return View(new ProcedureDetailsViewModel(
            procedure,
            repository.GetOfficesByIds(procedure.OfficeIds),
            related));
    }
}
