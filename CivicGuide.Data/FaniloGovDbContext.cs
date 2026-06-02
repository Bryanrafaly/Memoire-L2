using CivicGuide.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CivicGuide.Data;

public sealed class FaniloGovDbContext(DbContextOptions<FaniloGovDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUserEntity> Users => Set<ApplicationUserEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<ProcedureEntity> Procedures => Set<ProcedureEntity>();
    public DbSet<ProcedureStepEntity> ProcedureSteps => Set<ProcedureStepEntity>();
    public DbSet<RequiredDocumentEntity> RequiredDocuments => Set<RequiredDocumentEntity>();
    public DbSet<ProcedureTagEntity> ProcedureTags => Set<ProcedureTagEntity>();
    public DbSet<PublicServiceOfficeEntity> PublicServiceOffices => Set<PublicServiceOfficeEntity>();
    public DbSet<ProcedureOfficeEntity> ProcedureOffices => Set<ProcedureOfficeEntity>();
    public DbSet<PublicUpdateEntity> PublicUpdates => Set<PublicUpdateEntity>();
    public DbSet<SearchLogEntity> SearchLogs => Set<SearchLogEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUserEntity>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.FullName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(180).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(user => user.Role).HasMaxLength(30).IsRequired();
            entity.Property(user => user.Commune).HasMaxLength(80);
        });

        modelBuilder.Entity<CategoryEntity>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(category => category.Id);
            entity.HasIndex(category => category.Slug).IsUnique();
            entity.Property(category => category.Name).HasMaxLength(80).IsRequired();
            entity.Property(category => category.Description).HasMaxLength(500);
            entity.Property(category => category.Slug).HasMaxLength(90).IsRequired();
            entity.Property(category => category.Code).HasConversion<string>().HasMaxLength(50);
        });

        modelBuilder.Entity<ProcedureEntity>(entity =>
        {
            entity.ToTable("Procedures");
            entity.HasKey(procedure => procedure.Id);
            entity.HasIndex(procedure => procedure.Slug).IsUnique();
            entity.Property(procedure => procedure.Slug).HasMaxLength(120).IsRequired();
            entity.Property(procedure => procedure.Title).HasMaxLength(180).IsRequired();
            entity.Property(procedure => procedure.Summary).HasMaxLength(700).IsRequired();
            entity.Property(procedure => procedure.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(procedure => procedure.Audience).HasMaxLength(300);
            entity.Property(procedure => procedure.Eligibility).HasMaxLength(600);
            entity.Property(procedure => procedure.ProcessingTime).HasMaxLength(100);
            entity.Property(procedure => procedure.Cost).HasMaxLength(120);
            entity.Property(procedure => procedure.DepositLocation).HasMaxLength(220);
            entity.Property(procedure => procedure.LanguageLevel).HasMaxLength(80);
            entity.Property(procedure => procedure.LangCode).HasMaxLength(10);
            entity.Property(procedure => procedure.Status).HasMaxLength(40);
            entity.HasOne(procedure => procedure.CategoryRef)
                .WithMany(category => category.Procedures)
                .HasForeignKey(procedure => procedure.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProcedureStepEntity>(entity =>
        {
            entity.ToTable("ProcedureSteps");
            entity.HasKey(step => step.Id);
            entity.Property(step => step.Title).HasMaxLength(160).IsRequired();
            entity.Property(step => step.Description).HasMaxLength(900).IsRequired();
            entity.Property(step => step.Tips).HasMaxLength(500);
            entity.HasOne(step => step.Procedure)
                .WithMany(procedure => procedure.Steps)
                .HasForeignKey(step => step.ProcedureId);
        });

        modelBuilder.Entity<RequiredDocumentEntity>(entity =>
        {
            entity.ToTable("RequiredDocuments");
            entity.HasKey(document => document.Id);
            entity.Property(document => document.Name).HasMaxLength(180).IsRequired();
            entity.Property(document => document.Details).HasMaxLength(600).IsRequired();
            entity.Property(document => document.Format).HasMaxLength(120);
            entity.HasOne(document => document.Procedure)
                .WithMany(procedure => procedure.Documents)
                .HasForeignKey(document => document.ProcedureId);
        });

        modelBuilder.Entity<ProcedureTagEntity>(entity =>
        {
            entity.ToTable("ProcedureTags");
            entity.HasKey(tag => tag.Id);
            entity.Property(tag => tag.Value).HasMaxLength(80).IsRequired();
            entity.HasOne(tag => tag.Procedure)
                .WithMany(procedure => procedure.Tags)
                .HasForeignKey(tag => tag.ProcedureId);
        });

        modelBuilder.Entity<PublicServiceOfficeEntity>(entity =>
        {
            entity.ToTable("PublicServiceOffices");
            entity.HasKey(office => office.Id);
            entity.Property(office => office.Name).HasMaxLength(180).IsRequired();
            entity.Property(office => office.Type).HasMaxLength(100).IsRequired();
            entity.Property(office => office.Address).HasMaxLength(220).IsRequired();
            entity.Property(office => office.City).HasMaxLength(90).IsRequired();
            entity.Property(office => office.Commune).HasMaxLength(90);
            entity.Property(office => office.OpeningHours).HasMaxLength(120);
            entity.Property(office => office.Phone).HasMaxLength(60);
            entity.Property(office => office.Email).HasMaxLength(180);
        });

        modelBuilder.Entity<ProcedureOfficeEntity>(entity =>
        {
            entity.ToTable("ProcedureOffices");
            entity.HasKey(item => new { item.ProcedureId, item.OfficeId });
            entity.HasOne(item => item.Procedure)
                .WithMany(procedure => procedure.Offices)
                .HasForeignKey(item => item.ProcedureId);
            entity.HasOne(item => item.Office)
                .WithMany(office => office.Procedures)
                .HasForeignKey(item => item.OfficeId);
        });

        modelBuilder.Entity<PublicUpdateEntity>(entity =>
        {
            entity.ToTable("PublicUpdates");
            entity.HasKey(update => update.Id);
            entity.Property(update => update.Title).HasMaxLength(180).IsRequired();
            entity.Property(update => update.Message).HasMaxLength(700).IsRequired();
            entity.Property(update => update.Type).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<SearchLogEntity>(entity =>
        {
            entity.ToTable("SearchLogs");
            entity.HasKey(log => log.Id);
            entity.Property(log => log.Query).HasMaxLength(250).IsRequired();
        });
    }
}
