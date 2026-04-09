// src/Hei.Application/Interfaces/IRecommendationService.cs
using Hei.Application.DTOs.Recommendations;

namespace Hei.Application.Interfaces;

public interface IRecommendationService
{
    Task<List<RecommendationDto>> GenerateAsync(Guid assessmentId, string userId, CancellationToken ct = default);
    Task<List<RecommendationDto>> GetByAssessmentAsync(Guid assessmentId, CancellationToken ct = default);
}
