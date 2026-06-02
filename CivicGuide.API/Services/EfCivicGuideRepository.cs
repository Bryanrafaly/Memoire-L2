using CivicGuide.API.Models;
using CivicGuide.Data;
using CivicGuide.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CivicGuide.API.Services;

public sealed class EfCivicGuideRepository(FaniloGovDbContext context) : ICivicGuideRepository
{
    public IReadOnlyList<ProcedureCategoryInfo> GetCategories() =>
        context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToList()
            .Select(category => new ProcedureCategoryInfo(category.Code, category.Name, category.Slug, category.Description))
            .ToList();

    public IReadOnlyList<AdministrativeProcedure> GetProcedures(string? query = null, ProcedureCategory? category = null)
    {
        return SearchProcedures(new ProcedureSearchCriteria(query, category));
    }

    public IReadOnlyList<AdministrativeProcedure> SearchProcedures(ProcedureSearchCriteria criteria)
    {
        var procedures = QueryProcedures();
        var normalizedQuery = criteria.Query?.Trim();
        var normalizedCommune = criteria.Commune?.Trim();

        if (criteria.Category.HasValue)
        {
            procedures = procedures.Where(procedure => procedure.Category == criteria.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            procedures = procedures.Where(procedure =>
                procedure.Title.Contains(normalizedQuery) ||
                procedure.Summary.Contains(normalizedQuery) ||
                procedure.Tags.Any(tag => tag.Value.Contains(normalizedQuery)));
        }

        if (!string.IsNullOrWhiteSpace(normalizedCommune))
        {
            procedures = procedures.Where(procedure =>
                procedure.Offices.Any(link =>
                    link.Office.City.Contains(normalizedCommune) ||
                    link.Office.Commune.Contains(normalizedCommune) ||
                    link.Office.Address.Contains(normalizedCommune)));
        }

        procedures = criteria.Cost switch
        {
            ProcedureCostFilter.Free => procedures.Where(procedure => procedure.Cost.Contains("gratuit") || procedure.Cost.Contains("0 Ar")),
            ProcedureCostFilter.Paid => procedures.Where(procedure => !procedure.Cost.Contains("gratuit") && !procedure.Cost.Contains("0 Ar")),
            _ => procedures
        };

        var entities = procedures.ToList();
        var ordered = criteria.Sort switch
        {
            ProcedureSearchSort.UpdatedAt => entities.OrderByDescending(procedure => procedure.UpdatedAt),
            ProcedureSearchSort.Relevance when !string.IsNullOrWhiteSpace(normalizedQuery) => entities
                .OrderByDescending(procedure => procedure.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(procedure => procedure.Tags.Any(tag => tag.Value.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)))
                .ThenByDescending(procedure => procedure.Views),
            _ => entities.OrderByDescending(procedure => procedure.Views)
        };

        var results = ordered
            .Select(MapProcedure)
            .ToList();

        if (!string.IsNullOrWhiteSpace(normalizedQuery))
        {
            context.SearchLogs.Add(new SearchLogEntity
            {
                Query = normalizedQuery,
                ResultCount = results.Count,
                CreatedAt = DateTime.UtcNow
            });
            context.SaveChanges();
        }

        return results;
    }

    public AdministrativeProcedure? GetProcedureBySlug(string slug)
    {
        var procedure = QueryProcedures()
            .FirstOrDefault(procedure => procedure.Slug == slug);

        return procedure is null ? null : MapProcedure(procedure);
    }

    public IReadOnlyList<PublicServiceOffice> GetOffices() =>
        context.PublicServiceOffices
            .AsNoTracking()
            .OrderBy(office => office.Name)
            .ToList()
            .Select(MapOffice)
            .ToList();

    public IReadOnlyList<PublicServiceOffice> GetOfficesByIds(IEnumerable<int> ids)
    {
        var idSet = ids.ToHashSet();

        return context.PublicServiceOffices
            .AsNoTracking()
            .Where(office => idSet.Contains(office.Id))
            .OrderBy(office => office.Name)
            .ToList()
            .Select(MapOffice)
            .ToList();
    }

    public IReadOnlyList<PublicUpdate> GetUpdates() =>
        context.PublicUpdates
            .AsNoTracking()
            .OrderByDescending(update => update.PublishedAt)
            .ToList()
            .Select(update => new PublicUpdate(update.Title, update.Message, update.Type, update.PublishedAt))
            .ToList();

    public DashboardViewModel GetDashboard()
    {
        var procedures = QueryProcedures().ToList();
        var proceduresByCategory = procedures
            .GroupBy(procedure => procedure.Category)
            .ToDictionary(group => group.Key, group => group.Count());

        var highDemandZones = context.PublicServiceOffices
            .AsNoTracking()
            .Where(office => office.Commune != "")
            .Select(office => office.Commune)
            .Distinct()
            .Take(5)
            .ToList();

        return new DashboardViewModel(
            procedures.Count,
            context.PublicServiceOffices.Count(),
            context.PublicUpdates.Count(),
            procedures.Sum(procedure => procedure.Views),
            procedures.OrderByDescending(procedure => procedure.Views).Take(4).Select(MapProcedure).ToList(),
            proceduresByCategory,
            highDemandZones,
            BuildDailyActivity(procedures));
    }

    public AdministrativeProcedure CreateProcedure(ProcedureInput input)
    {
        var procedure = new ProcedureEntity();
        ApplyInput(procedure, input);

        context.Procedures.Add(procedure);
        context.SaveChanges();

        return GetProcedureBySlug(procedure.Slug) ?? MapProcedure(procedure);
    }

    public bool UpdateProcedure(int id, ProcedureInput input)
    {
        var procedure = context.Procedures
            .Include(item => item.Tags)
            .Include(item => item.Steps)
            .Include(item => item.Documents)
            .Include(item => item.Offices)
            .FirstOrDefault(item => item.Id == id);

        if (procedure is null)
        {
            return false;
        }

        ApplyInput(procedure, input);
        context.SaveChanges();
        return true;
    }

    public bool DeleteProcedure(int id)
    {
        var procedure = context.Procedures.FirstOrDefault(item => item.Id == id);

        if (procedure is null)
        {
            return false;
        }

        context.Procedures.Remove(procedure);
        context.SaveChanges();
        return true;
    }

    private IQueryable<ProcedureEntity> QueryProcedures() =>
        context.Procedures
            .AsNoTracking()
            .Include(procedure => procedure.Tags)
            .Include(procedure => procedure.Steps)
            .Include(procedure => procedure.Documents)
            .Include(procedure => procedure.Offices)
                .ThenInclude(link => link.Office);

    private void ApplyInput(ProcedureEntity procedure, ProcedureInput input)
    {
        procedure.Slug = input.Slug.Trim();
        procedure.Title = input.Title.Trim();
        procedure.Summary = input.Summary.Trim();
        procedure.Category = input.Category;
        procedure.CategoryId = context.Categories.FirstOrDefault(category => category.Code == input.Category)?.Id;
        procedure.Audience = input.Audience.Trim();
        procedure.Eligibility = input.Eligibility.Trim();
        procedure.ProcessingTime = input.ProcessingTime.Trim();
        procedure.Cost = input.Cost.Trim();
        procedure.DepositLocation = input.DepositLocation.Trim();
        procedure.LanguageLevel = input.LanguageLevel.Trim();
        procedure.LangCode = input.LangCode.Trim();
        procedure.Status = input.Status.Trim();
        procedure.UpdatedAt = DateTime.UtcNow;

        procedure.Tags.Clear();
        procedure.Tags.AddRange(input.Tags.Select(tag => new ProcedureTagEntity { Value = tag.Trim() }));

        procedure.Steps.Clear();
        procedure.Steps.AddRange(input.Steps.Select(step => new ProcedureStepEntity
        {
            Order = step.Order,
            Title = step.Title.Trim(),
            Description = step.Description.Trim()
        }));

        procedure.Documents.Clear();
        procedure.Documents.AddRange(input.Documents.Select(document => new RequiredDocumentEntity
        {
            Name = document.Name.Trim(),
            Details = document.Details.Trim(),
            IsMandatory = document.IsMandatory
        }));

        procedure.Offices.Clear();
        procedure.Offices.AddRange(input.OfficeIds.Distinct().Select(officeId => new ProcedureOfficeEntity { OfficeId = officeId }));
    }

    private static AdministrativeProcedure MapProcedure(ProcedureEntity procedure) =>
        new()
        {
            Id = procedure.Id,
            Slug = procedure.Slug,
            Title = procedure.Title,
            Summary = procedure.Summary,
            Category = procedure.Category,
            Audience = procedure.Audience,
            Eligibility = procedure.Eligibility,
            ProcessingTime = procedure.ProcessingTime,
            Cost = procedure.Cost,
            DepositLocation = procedure.DepositLocation,
            LanguageLevel = procedure.LanguageLevel,
            Tags = procedure.Tags.Select(tag => tag.Value).ToList(),
            Steps = procedure.Steps.OrderBy(step => step.Order).Select(step => new ProcedureStep(step.Order, step.Title, step.Description)).ToList(),
            Documents = procedure.Documents.Select(document => new RequiredDocument(document.Name, document.Details, document.IsMandatory)).ToList(),
            OfficeIds = procedure.Offices.Select(office => office.OfficeId).ToList(),
            Views = procedure.Views,
            UpdatedAt = procedure.UpdatedAt
        };

    private static PublicServiceOffice MapOffice(PublicServiceOfficeEntity office) =>
        new(office.Id, office.Name, office.Type, office.Address, office.City, office.OpeningHours, office.Phone, office.Email, office.Latitude, office.Longitude);

    private static IReadOnlyList<DashboardTrendPoint> BuildDailyActivity(IReadOnlyList<ProcedureEntity> procedures)
    {
        var startDate = DateTime.Today.AddDays(-29);
        var totalViews = Math.Max(procedures.Sum(procedure => procedure.Views), 1);

        return Enumerable.Range(0, 30)
            .Select(index =>
            {
                var date = startDate.AddDays(index);
                var recentlyUpdated = procedures.Count(procedure => procedure.UpdatedAt.Date <= date.Date && procedure.UpdatedAt.Date >= date.AddDays(-7).Date);
                var dailyWeight = 0.72 + (index % 7 * 0.055) + (recentlyUpdated * 0.035);
                var views = Math.Max(8, (int)Math.Round(totalViews / 30.0 * dailyWeight));
                var searches = Math.Max(2, views / 7 + recentlyUpdated);

                return new DashboardTrendPoint(date, views, searches);
            })
            .ToList();
    }
}