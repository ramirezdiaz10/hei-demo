// src/Hei.Application/Interfaces/IScoringService.cs
using Hei.Application.DTOs.Scoring;

namespace Hei.Application.Interfaces;

public interface IScoringService
{
    Task<AssessmentScoreDto> CalculateAsync(Guid assessmentId, string userId, CancellationToken ct = default);
    Task<AssessmentScoreDto?> GetByAssessmentAsync(Guid assessmentId, CancellationToken ct = default);
}
