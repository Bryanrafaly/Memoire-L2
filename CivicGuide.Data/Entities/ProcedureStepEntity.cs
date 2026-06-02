namespace CivicGuide.Data.Entities;
public sealed class ProcedureStepEntity
{
    public ProcedureStepEntity() { }
    public ProcedureStepEntity(int order, string title, string description)
    {
        Order = order;
        Title = title;
        Description = description;
    }
    public int Id { get; set; }
    public int ProcedureId { get; set; }
    public ProcedureEntity Procedure { get; set; } = null!;
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Tips { get; set; }
}