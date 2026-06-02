using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record ProcedureSearchViewModel(
    string? Query,
    ProcedureCategory? Category,
    string? Commune,
    ProcedureCostFilter Cost,
    ProcedureSearchSort Sort,
    IReadOnlyList<AdministrativeProcedure> Procedures,
    IReadOnlyList<ProcedureCategory> Categories,
    IReadOnlyList<string> Communes);
