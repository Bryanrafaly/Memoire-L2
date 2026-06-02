using CivicGuide.Data;
using CivicGuide.API.Models;

namespace CivicGuide.API.Services;

public interface ICivicGuideRepository
{
    IReadOnlyList<ProcedureCategoryInfo> GetCategories();
    IReadOnlyList<AdministrativeProcedure> GetProcedures(string? query = null, ProcedureCategory? category = null);
    IReadOnlyList<AdministrativeProcedure> SearchProcedures(ProcedureSearchCriteria criteria);
    AdministrativeProcedure? GetProcedureBySlug(string slug);
    IReadOnlyList<PublicServiceOffice> GetOffices();
    IReadOnlyList<PublicServiceOffice> GetOfficesByIds(IEnumerable<int> ids);
    IReadOnlyList<PublicUpdate> GetUpdates();
    DashboardViewModel GetDashboard();
    AdministrativeProcedure CreateProcedure(ProcedureInput input);
    bool UpdateProcedure(int id, ProcedureInput input);
    bool DeleteProcedure(int id);
}
