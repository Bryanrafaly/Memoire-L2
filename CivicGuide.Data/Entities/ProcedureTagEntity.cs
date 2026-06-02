namespace CivicGuide.Data.Entities;

public sealed class ProcedureTagEntity
{
    public int Id { get; set; }
    public int ProcedureId { get; set; }
    public ProcedureEntity Procedure { get; set; } = null!;
    public string Value { get; set; } = string.Empty;
}
