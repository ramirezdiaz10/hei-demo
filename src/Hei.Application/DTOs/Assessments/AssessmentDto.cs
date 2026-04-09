// src/Hei.Application/DTOs/Assessments/AssessmentDto.cs
namespace Hei.Application.DTOs.Assessments;

public class AssessmentDto
{
    public Guid Id { get; set; }
    public Guid SolutionId { get; set; }
    public string SolutionName { get; set; } = string.Empty;
    public Guid HeiModelVersionId { get; set; }
    public string HeiModelVersionNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string EvaluatorId { get; set; } = string.Empty;
    public string? ReviewerId { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int ResponseCount { get; set; }
    public int TotalCriteriaCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAssessmentRequest
{
    public Guid SolutionId { get; set; }
    public Guid HeiModelVersionId { get; set; }
    public string Title { get; set; } = string.Empty;
}

public class AssessmentResponseDto
{
    public Guid Id { get; set; }
    public Guid AssessmentId { get; set; }
    public Guid HeiCriterionId { get; set; }
    public string CriterionCode { get; set; } = string.Empty;
    public string CriterionName { get; set; } = string.Empty;
    public decimal RawValue { get; set; }
    public decimal NormalizedValue { get; set; }
    public string? Justification { get; set; }
    public string? Notes { get; set; }
    public DateTime RespondedAt { get; set; }
    public int EvidenceCount { get; set; }
}

public class SubmitResponseRequest
{
    public Guid AssessmentId { get; set; }
    public Guid HeiCriterionId { get; set; }
    public decimal RawValue { get; set; }
    public string? Justification { get; set; }
    public string? Notes { get; set; }
}

public class AssignReviewerRequest
{
    public string ReviewerId { get; set; } = string.Empty;
}
