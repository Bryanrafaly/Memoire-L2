namespace CivicGuide.API.Models;

public sealed record RequiredDocument(string Name, string Details, bool IsMandatory = true);
