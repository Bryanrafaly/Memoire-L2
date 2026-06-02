using CivicGuide.Data;
namespace CivicGuide.API.Models;

public sealed record DashboardViewModel(
    int ProcedureCount,
    int OfficeCount,
    int UpdateCount,
    int TotalViews,
    IReadOnlyList<AdministrativeProcedure> MostViewedProcedures,
    IReadOnlyDictionary<ProcedureCategory, int> ProceduresByCategory,
    IReadOnlyList<string> HighDemandZones,
    IReadOnlyList<DashboardTrendPoint> DailyActivity);

public sealed record DashboardTrendPoint(
    DateTime Date,
    int Views,
    int Searches);
