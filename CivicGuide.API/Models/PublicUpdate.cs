namespace CivicGuide.API.Models;

public sealed record PublicUpdate(
    string Title,
    string Message,
    string Type,
    DateTime PublishedAt);
