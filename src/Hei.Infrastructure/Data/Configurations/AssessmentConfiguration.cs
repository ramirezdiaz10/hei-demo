// src/Hei.Infrastructure/Data/Configurations/AssessmentConfiguration.cs
using Hei.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hei.Infrastructure.Data.Configurations;

public class SolutionConfiguration : IEntityTypeConfiguration<Solution>
{
    public void Configure(EntityTypeBuilder<Solution> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Vendor).HasMaxLength(200);
        builder.Property(e => e.Version).HasMaxLength(50);
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.WebsiteUrl).HasMaxLength(500);
        builder.Property(e => e.LicenseType).HasMaxLength(100);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.Assessments).WithOne(a => a.Solution).HasForeignKey(a => a.SolutionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(300).IsRequired();
        builder.Property(e => e.EvaluatorId).HasMaxLength(450).IsRequired();
        builder.Property(e => e.ReviewerId).HasMaxLength(450);
        builder.Property(e => e.ClosedSnapshot).HasColumnType("text");
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasOne(e => e.HeiModelVersion).WithMany(v => v.Assessments).HasForeignKey(e => e.HeiModelVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.Responses).WithOne(r => r.Assessment).HasForeignKey(r => r.AssessmentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.Recommendations).WithOne(r => r.Assessment).HasForeignKey(r => r.AssessmentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Score).WithOne(s => s.Assessment).HasForeignKey<AssessmentScore>(s => s.AssessmentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class AssessmentResponseConfiguration : IEntityTypeConfiguration<AssessmentResponse>
{
    public void Configure(EntityTypeBuilder<AssessmentResponse> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.RawValue).HasPrecision(10, 4);
        builder.Property(e => e.NormalizedValue).HasPrecision(10, 4);
        builder.Property(e => e.Justification).HasMaxLength(4000);
        builder.Property(e => e.Notes).HasMaxLength(4000);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasOne(e => e.HeiCriterion).WithMany(c => c.Responses).HasForeignKey(e => e.HeiCriterionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.EvidenceItems).WithOne(ei => ei.AssessmentResponse).HasForeignKey(ei => ei.AssessmentResponseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(e => new { e.AssessmentId, e.HeiCriterionId }).IsUnique().HasFilter("\"IsDeleted\" = false");
    }
}

public class EvidenceItemConfiguration : IEntityTypeConfiguration<EvidenceItem>
{
    public void Configure(EntityTypeBuilder<EvidenceItem> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FileName).HasMaxLength(500).IsRequired();
        builder.Property(e => e.StoragePath).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.ContentType).HasMaxLength(200);
        builder.Property(e => e.HashAlgorithm).HasMaxLength(20);
        builder.Property(e => e.HashValue).HasMaxLength(128);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.Versions).WithOne(v => v.EvidenceItem).HasForeignKey(v => v.EvidenceItemId);
    }
}

public class EvidenceVersionConfiguration : IEntityTypeConfiguration<EvidenceVersion>
{
    public void Configure(EntityTypeBuilder<EvidenceVersion> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.StoragePath).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.HashValue).HasMaxLength(128);
        builder.Property(e => e.ChangeReason).HasMaxLength(1000);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class AssessmentScoreConfiguration : IEntityTypeConfiguration<AssessmentScore>
{
    public void Configure(EntityTypeBuilder<AssessmentScore> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.GlobalScore).HasPrecision(10, 2);
        builder.Property(e => e.FailedGatesCodes).HasMaxLength(2000);
        builder.Property(e => e.RiskIndex).HasPrecision(10, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.DimensionScores).WithOne(ds => ds.AssessmentScore).HasForeignKey(ds => ds.AssessmentScoreId);
    }
}

public class AssessmentDimensionScoreConfiguration : IEntityTypeConfiguration<AssessmentDimensionScore>
{
    public void Configure(EntityTypeBuilder<AssessmentDimensionScore> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.DimensionScore).HasPrecision(10, 2);
        builder.Property(e => e.WeightUsed).HasPrecision(5, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasOne(e => e.HeiDimension).WithMany().HasForeignKey(e => e.HeiDimensionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class RecommendationConfiguration : IEntityTypeConfiguration<Recommendation>
{
    public void Configure(EntityTypeBuilder<Recommendation> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasOne(e => e.HeiCriterion).WithMany().HasForeignKey(e => e.HeiCriterionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.RecommendationTemplate).WithMany().HasForeignKey(e => e.RecommendationTemplateId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class RecommendationTemplateConfiguration : IEntityTypeConfiguration<RecommendationTemplate>
{
    public void Configure(EntityTypeBuilder<RecommendationTemplate> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.ThresholdBelow).HasPrecision(5, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasOne(e => e.HeiCriterion).WithMany().HasForeignKey(e => e.HeiCriterionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.EntityType).HasMaxLength(200).IsRequired();
        builder.Property(e => e.EntityId).HasMaxLength(450).IsRequired();
        builder.Property(e => e.UserId).HasMaxLength(450).IsRequired();
        builder.Property(e => e.UserName).HasMaxLength(256);
        builder.Property(e => e.OldValues).HasColumnType("text");
        builder.Property(e => e.NewValues).HasColumnType("text");
        builder.Property(e => e.CorrelationId).HasMaxLength(100);
        builder.Property(e => e.IpAddress).HasMaxLength(50);
        builder.HasIndex(e => new { e.EntityType, e.EntityId });
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.Timestamp);
    }
}
