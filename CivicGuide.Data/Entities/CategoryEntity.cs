using CivicGuide.Data.Entities;

namespace CivicGuide.Data.Entities;

public sealed class CategoryEntity
{
    public int Id { get; set; }
    public ProcedureCategory Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public List<ProcedureEntity> Procedures { get; set; } = [];
}
