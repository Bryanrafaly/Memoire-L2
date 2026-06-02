using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record AdministrativeProcedure
{
    public required int Id { get; init; }
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }
    public required ProcedureCategory Category { get; init; }
    public required string Audience { get; init; }
    public required string Eligibility { get; init; }
    public required string ProcessingTime { get; init; }
    public required string Cost { get; init; }
    public required string DepositLocation { get; init; }
    public required string LanguageLevel { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public required IReadOnlyList<ProcedureStep> Steps { get; init; }
    public required IReadOnlyList<RequiredDocument> Documents { get; init; }
    public required IReadOnlyList<int> OfficeIds { get; init; }
    public int Views { get; init; }
    public DateTime UpdatedAt { get; init; }
}
