namespace CivicGuide.API.Models;
public sealed record ProcedureDetailsViewModel(
    AdministrativeProcedure Procedure,
    IReadOnlyList<PublicServiceOffice> Offices,
    IReadOnlyList<AdministrativeProcedure> Related);
