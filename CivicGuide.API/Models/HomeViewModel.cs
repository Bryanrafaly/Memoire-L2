namespace CivicGuide.API.Models;
public sealed record HomeViewModel(
    IReadOnlyList<AdministrativeProcedure> FeaturedProcedures,
    IReadOnlyList<PublicServiceOffice> FeaturedOffices,
    IReadOnlyList<PublicUpdate> Updates,
    int ProcedureCount,
    int OfficeCount);
