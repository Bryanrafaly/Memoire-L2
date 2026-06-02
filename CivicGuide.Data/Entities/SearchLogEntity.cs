namespace CivicGuide.Data.Entities;

public sealed class SearchLogEntity
{
    public int Id { get; set; }
    public string Query { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public int ResultCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
