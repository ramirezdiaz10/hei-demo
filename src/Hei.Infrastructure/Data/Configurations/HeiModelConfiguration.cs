// src/Hei.Infrastructure/Data/Configurations/HeiModelConfiguration.cs
using Hei.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hei.Infrastructure.Data.Configurations;

public class HeiModelConfiguration : IEntityTypeConfiguration<HeiModel>
{
    public void Configure(EntityTypeBuilder<HeiModel> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(e => e.Code).IsUnique();
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.Versions).WithOne(v => v.HeiModel).HasForeignKey(v => v.HeiModelId);
    }
}

public class HeiModelVersionConfiguration : IEntityTypeConfiguration<HeiModelVersion>
{
    public void Configure(EntityTypeBuilder<HeiModelVersion> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.VersionNumber).HasMaxLength(20).IsRequired();
        builder.Property(e => e.ReleaseNotes).HasMaxLength(4000);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.Dimensions).WithOne(d => d.HeiModelVersion).HasForeignKey(d => d.HeiModelVersionId);
    }
}

public class HeiDimensionConfiguration : IEntityTypeConfiguration<HeiDimension>
{
    public void Configure(EntityTypeBuilder<HeiDimension> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.Code).HasMaxLength(20).IsRequired();
        builder.Property(e => e.Weight).HasPrecision(5, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.Criteria).WithOne(c => c.HeiDimension).HasForeignKey(c => c.HeiDimensionId);
    }
}

public class HeiCriterionConfiguration : IEntityTypeConfiguration<HeiCriterion>
{
    public void Configure(EntityTypeBuilder<HeiCriterion> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Code).HasMaxLength(20).IsRequired();
        builder.Property(e => e.Name).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.Weight).HasPrecision(5, 2);
        builder.Property(e => e.ImpactFactor).HasPrecision(3, 2);
        builder.Property(e => e.ProbabilityFactor).HasPrecision(3, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasMany(e => e.EvidenceRequirements).WithOne(er => er.HeiCriterion).HasForeignKey(er => er.HeiCriterionId);
    }
}

public class HeiEvidenceRequirementConfiguration : IEntityTypeConfiguration<HeiEvidenceRequirement>
{
    public void Configure(EntityTypeBuilder<HeiEvidenceRequirement> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
