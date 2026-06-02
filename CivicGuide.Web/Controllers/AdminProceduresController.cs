using CivicGuide.API.Models;
using CivicGuide.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicGuide.Web.Controllers;

[Authorize(Roles = "Admin,Agent")]
public sealed class AdminProceduresController(ICivicGuideRepository repository) : Controller
{
    public IActionResult Index()
    {
        return View(repository.GetProcedures());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Edit", new ProcedureEditViewModel
        {
            AvailableOffices = repository.GetOffices()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProcedureEditViewModel model)
    {
        model.AvailableOffices = repository.GetOffices();

        if (!ModelState.IsValid)
        {
            return View("Edit", model);
        }

        var procedure = repository.CreateProcedure(ToInput(model));
        return RedirectToAction(nameof(Edit), new { id = procedure.Id });
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var procedure = repository.GetProcedures().FirstOrDefault(item => item.Id == id);

        if (procedure is null)
        {
            return NotFound();
        }

        return View(ProcedureEditViewModel.FromProcedure(procedure, repository.GetOffices()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProcedureEditViewModel model)
    {
        model.Id = id;
        model.AvailableOffices = repository.GetOffices();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!repository.UpdateProcedure(id, ToInput(model)))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        repository.DeleteProcedure(id);
        return RedirectToAction(nameof(Index));
    }

    private static ProcedureInput ToInput(ProcedureEditViewModel model) =>
        new(
            model.Slug,
            model.Title,
            model.Summary,
            model.Category,
            model.Audience,
            model.Eligibility,
            model.ProcessingTime,
            model.Cost,
            model.DepositLocation,
            model.LanguageLevel,
            model.LangCode,
            model.Status,
            ParseTags(model.TagsText),
            ParseSteps(model.StepsText),
            ParseDocuments(model.DocumentsText),
            model.OfficeIds);

    private static IReadOnlyList<string> ParseTags(string text) =>
        text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static IReadOnlyList<ProcedureStep> ParseSteps(string text)
    {
        var lines = SplitLines(text);

        return lines.Select((line, index) =>
        {
            var parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            return new ProcedureStep(
                index + 1,
                parts[0],
                parts.Length > 1 ? parts[1] : parts[0]);
        }).ToList();
    }

    private static IReadOnlyList<RequiredDocument> ParseDocuments(string text) =>
        SplitLines(text)
            .Select(line =>
            {
                var parts = line.Split('|', 3, StringSplitOptions.TrimEntries);
                return new RequiredDocument(
                    parts[0],
                    parts.Length > 1 ? parts[1] : string.Empty,
                    parts.Length < 3 || !parts[2].Equals("optionnel", StringComparison.OrdinalIgnoreCase));
            })
            .ToList();

    private static IReadOnlyList<string> SplitLines(string text) =>
        text.Split([Environment.NewLine, "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
