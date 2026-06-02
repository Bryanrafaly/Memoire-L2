namespace CivicGuide.API.Models;
public sealed record ProcedureSuggestion(
    string Label,
    string? Category,
    string? Slug,
    string Type);
