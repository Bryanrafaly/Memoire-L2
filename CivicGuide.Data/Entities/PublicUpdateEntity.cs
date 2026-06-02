namespace CivicGuide.Data.Entities;

public sealed class PublicUpdateEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
}
