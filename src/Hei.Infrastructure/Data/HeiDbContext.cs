// src/Hei.Infrastructure/Data/HeiDbContext.cs
using Hei.Domain.Entities;
using Hei.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Hei.Infrastructure.Data;

/// <summary>Contexto de base de datos principal de HEI.</summary>
public class HeiDbContext : IdentityDbContext<ApplicationUser>
{
    public HeiDbContext(DbContextOptions<HeiDbContext> options) : base(options) { }

    public DbSet<HeiModel> HeiModels => Set<HeiModel>();
    public DbSet<HeiModelVersion> HeiModelVersions => Set<HeiModelVersion>();
    public DbSet<HeiDimension> HeiDimensions => Set<HeiDimension>();
    public DbSet<HeiCriterion> HeiCriteria => Set<HeiCriterion>();
    public DbSet<HeiEvidenceRequirement> HeiEvidenceRequirements => Set<HeiEvidenceRequirement>();
    public DbSet<Solution> Solutions => Set<Solution>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<AssessmentResponse> AssessmentResponses => Set<AssessmentResponse>();
    public DbSet<EvidenceItem> EvidenceItems => Set<EvidenceItem>();
    public DbSet<EvidenceVersion> EvidenceVersions => Set<EvidenceVersion>();
    public DbSet<AssessmentScore> AssessmentScores => Set<AssessmentScore>();
    public DbSet<AssessmentDimensionScore> AssessmentDimensionScores => Set<AssessmentDimensionScore>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<RecommendationTemplate> RecommendationTemplates => Set<RecommendationTemplate>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // ValueConverter global: garantiza que todos los DateTime enviados a PostgreSQL
    // tengan Kind=Utc, requerido por Npgsql 6+ para columnas 'timestamp with time zone'.
    // Actúa antes del binding de parámetros de Npgsql, evitando el error de Kind=Unspecified.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcNullableDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(HeiDbContext).Assembly);
    }
}

/// <summary>Normaliza DateTime a Kind=Utc antes de escribir en PostgreSQL (timestamp with time zone).</summary>
public class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter() : base(
        d => DateTime.SpecifyKind(d, DateTimeKind.Utc),
        d => DateTime.SpecifyKind(d, DateTimeKind.Utc)) { }
}

/// <summary>Versión nullable del converter UTC para DateTime?.</summary>
public class UtcNullableDateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public UtcNullableDateTimeConverter() : base(
        d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : (DateTime?)null,
        d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : (DateTime?)null) { }
}
