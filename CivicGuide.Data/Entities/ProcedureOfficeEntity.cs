namespace CivicGuide.Data.Entities;

public sealed class ProcedureOfficeEntity
{
    public int ProcedureId { get; set; }
    public ProcedureEntity Procedure { get; set; } = null!;

    public int OfficeId { get; set; }
    public PublicServiceOfficeEntity Office { get; set; } = null!;
}
