namespace CivicGuide.Data.Entities;
public sealed class RequiredDocumentEntity
{
    public RequiredDocumentEntity() { }
    public RequiredDocumentEntity(string name, string details, bool isMandatory = true)
    {
        Name = name;
        Details = details;
        IsMandatory = isMandatory;
    }
    public int Id { get; set; }
    public int ProcedureId { get; set; }
    public ProcedureEntity Procedure { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public string? Format { get; set; }
}