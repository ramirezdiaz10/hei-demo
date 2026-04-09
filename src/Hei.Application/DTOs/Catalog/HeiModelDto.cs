// src/Hei.Application/DTOs/Catalog/HeiModelDto.cs
namespace Hei.Application.DTOs.Catalog;

public class HeiModelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int VersionCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateHeiModelRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class HeiModelVersionDto
{
    public Guid Id { get; set; }
    public Guid HeiModelId { get; set; }
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? PublishedAt { get; set; }
    public string? ReleaseNotes { get; set; }
    public int DimensionCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateHeiModelVersionRequest
{
    public Guid HeiModelId { get; set; }
    public string VersionNumber { get; set; } = string.Empty;
    public string? ReleaseNotes { get; set; }
}

public class HeiDimensionDto
{
    public Guid Id { get; set; }
    public Guid HeiModelVersionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public decimal Weight { get; set; }
    public int CriteriaCount { get; set; }
}

public class CreateHeiDimensionRequest
{
    public Guid HeiModelVersionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public decimal Weight { get; set; }
}

public class HeiCriterionDto
{
    public Guid Id { get; set; }
    public Guid HeiDimensionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Importance { get; set; } = string.Empty;
    public string EvaluationMethod { get; set; } = string.Empty;
    public string ResponseScale { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public int SortOrder { get; set; }
    public bool RequiresEvidence { get; set; }
    public decimal ImpactFactor { get; set; }
    public decimal ProbabilityFactor { get; set; }
}

public class CreateHeiCriterionRequest
{
    public Guid HeiDimensionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Importance { get; set; } = string.Empty;
    public string EvaluationMethod { get; set; } = string.Empty;
    public string ResponseScale { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public int SortOrder { get; set; }
    public bool RequiresEvidence { get; set; }
    public decimal ImpactFactor { get; set; } = 0.5m;
    public decimal ProbabilityFactor { get; set; } = 0.5m;
}
