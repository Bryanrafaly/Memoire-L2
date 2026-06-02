using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record ProcedureCategoryInfo(
    ProcedureCategory Code,
    string Name,
    string Slug,
    string Description);
