using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record ProcedureInput(
    string Slug,
    string Title,
    string Summary,
    ProcedureCategory Category,
    string Audience,
    string Eligibility,
    string ProcessingTime,
    string Cost,
    string DepositLocation,
    string LanguageLevel,
    string LangCode,
    string Status,
    IReadOnlyList<string> Tags,
    IReadOnlyList<ProcedureStep> Steps,
    IReadOnlyList<RequiredDocument> Documents,
    IReadOnlyList<int> OfficeIds);
