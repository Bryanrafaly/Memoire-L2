using CivicGuide.Data.Entities;

namespace CivicGuide.Data.Entities;

public sealed class ProcedureEntity
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public ProcedureCategory Category { get; set; }
    public int? CategoryId { get; set; }
    public CategoryEntity? CategoryRef { get; set; }
    public string Audience { get; set; } = string.Empty;
    public string Eligibility { get; set; } = string.Empty;
    public string ProcessingTime { get; set; } = string.Empty;
    public string Cost { get; set; } = string.Empty;
    public string DepositLocation { get; set; } = string.Empty;
    public string LanguageLevel { get; set; } = string.Empty;
    public string LangCode { get; set; } = "fr";
    public string Status { get; set; } = "Publie";
    public int Views { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<ProcedureTagEntity> Tags { get; set; } = [];
    public List<ProcedureStepEntity> Steps { get; set; } = [];
    public List<RequiredDocumentEntity> Documents { get; set; } = [];
    public List<ProcedureOfficeEntity> Offices { get; set; } = [];
}
