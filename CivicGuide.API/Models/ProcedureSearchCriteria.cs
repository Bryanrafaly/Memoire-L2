using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record ProcedureSearchCriteria(
    string? Query = null,
    ProcedureCategory? Category = null,
    string? Commune = null,
    ProcedureCostFilter Cost = ProcedureCostFilter.All,
    ProcedureSearchSort Sort = ProcedureSearchSort.Popularity);

public enum ProcedureCostFilter
{
    All,
    Free,
    Paid
}

public enum ProcedureSearchSort
{
    Relevance,
    Popularity,
    UpdatedAt
}
