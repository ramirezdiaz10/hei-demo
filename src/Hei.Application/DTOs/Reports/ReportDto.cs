// src/Hei.Application/DTOs/Reports/ReportDto.cs
namespace Hei.Application.DTOs.Reports;

/// <summary>Reporte completo de una evaluación cerrada.</summary>
public class AssessmentReportDto
{
    public Guid AssessmentId { get; set; }
    public string AssessmentTitle { get; set; } = string.Empty;
    public string SolutionName { get; set; } = string.Empty;
    public string SolutionVendor { get; set; } = string.Empty;
    public string HeiModelName { get; set; } = string.Empty;
    public string HeiVersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string EvaluatorId { get; set; } = string.Empty;
    public string? ReviewerId { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Scoring
    public decimal GlobalScore { get; set; }
    public string Classification { get; set; } = string.Empty;
    public int GatesFailedCount { get; set; }
    public List<string> FailedGatesCodes { get; set; } = new();
    public decimal RiskIndex { get; set; }
    public string RiskLevel { get; set; } = string.Empty;

    // Detalle por dimensión
    public List<DimensionReportDto> Dimensions { get; set; } = new();

    // Recomendaciones
    public List<RecommendationReportDto> Recommendations { get; set; } = new();
}

public class DimensionReportDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public decimal Weight { get; set; }
    public List<CriterionReportDto> Criteria { get; set; } = new();
}

public class CriterionReportDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Importance { get; set; } = string.Empty;
    public decimal RawValue { get; set; }
    public decimal NormalizedValue { get; set; }
    public decimal Weight { get; set; }
    public string? Justification { get; set; }
    public int EvidenceCount { get; set; }
    public bool IsGateFailed { get; set; }
}

public class RecommendationReportDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? CriterionCode { get; set; }
}
