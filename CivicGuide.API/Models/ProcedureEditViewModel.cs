using CivicGuide.Data;
using System.ComponentModel.DataAnnotations;

namespace CivicGuide.API.Models;

public sealed class ProcedureEditViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(180, ErrorMessage = "Le titre ne doit pas depasser 180 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le slug est obligatoire.")]
    [RegularExpression("^[a-z0-9-]+$", ErrorMessage = "Le slug doit contenir uniquement minuscules, chiffres et tirets.")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le resume est obligatoire.")]
    [StringLength(700, ErrorMessage = "Le resume ne doit pas depasser 700 caracteres.")]
    public string Summary { get; set; } = string.Empty;

    public ProcedureCategory Category { get; set; }

    [StringLength(300)]
    public string Audience { get; set; } = string.Empty;

    [StringLength(600)]
    public string Eligibility { get; set; } = string.Empty;

    [StringLength(100)]
    public string ProcessingTime { get; set; } = string.Empty;

    [StringLength(120)]
    public string Cost { get; set; } = string.Empty;

    [StringLength(220)]
    public string DepositLocation { get; set; } = string.Empty;

    [StringLength(80)]
    public string LanguageLevel { get; set; } = "Simple";

    [StringLength(10)]
    public string LangCode { get; set; } = "fr";

    [StringLength(40)]
    public string Status { get; set; } = "Publie";

    public string TagsText { get; set; } = string.Empty;
    public string StepsText { get; set; } = string.Empty;
    public string DocumentsText { get; set; } = string.Empty;
    public List<int> OfficeIds { get; set; } = [];
    public IReadOnlyList<PublicServiceOffice> AvailableOffices { get; set; } = [];

    public static ProcedureEditViewModel FromProcedure(AdministrativeProcedure procedure, IReadOnlyList<PublicServiceOffice> offices) =>
        new()
        {
            Id = procedure.Id,
            Title = procedure.Title,
            Slug = procedure.Slug,
            Summary = procedure.Summary,
            Category = procedure.Category,
            Audience = procedure.Audience,
            Eligibility = procedure.Eligibility,
            ProcessingTime = procedure.ProcessingTime,
            Cost = procedure.Cost,
            DepositLocation = procedure.DepositLocation,
            LanguageLevel = procedure.LanguageLevel,
            LangCode = "fr",
            Status = "Publie",
            TagsText = string.Join(", ", procedure.Tags),
            StepsText = string.Join(Environment.NewLine, procedure.Steps.OrderBy(step => step.Order).Select(step => $"{step.Title} | {step.Description}")),
            DocumentsText = string.Join(Environment.NewLine, procedure.Documents.Select(document => $"{document.Name} | {document.Details} | {(document.IsMandatory ? "obligatoire" : "optionnel")}")),
            OfficeIds = procedure.OfficeIds.ToList(),
            AvailableOffices = offices
        };
}
