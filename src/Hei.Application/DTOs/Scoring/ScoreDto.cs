// src/Hei.Application/DTOs/Scoring/ScoreDto.cs
namespace Hei.Application.DTOs.Scoring;

public class AssessmentScoreDto
{
    public Guid Id { get; set; }
    public Guid AssessmentId { get; set; }
    public decimal GlobalScore { get; set; }
    public string Classification { get; set; } = string.Empty;
    public int GatesFailedCount { get; set; }
    public List<string> FailedGatesCodes { get; set; } = new();
    public decimal RiskIndex { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public DateTime CalculatedAt { get; set; }
    public List<DimensionScoreDto> DimensionScores { get; set; } = new();
}

public class DimensionScoreDto
{
    public Guid HeiDimensionId { get; set; }
    public string DimensionName { get; set; } = string.Empty;
    public string DimensionCode { get; set; } = string.Empty;
    public decimal DimensionScore { get; set; }
    public decimal WeightUsed { get; set; }
    public int CriteriaEvaluatedCount { get; set; }
    public int CriteriaTotalCount { get; set; }
}
