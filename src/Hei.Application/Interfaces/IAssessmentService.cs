// src/Hei.Application/Interfaces/IAssessmentService.cs
using Hei.Application.DTOs.Assessments;
using Hei.Application.DTOs.Scoring;

namespace Hei.Application.Interfaces;

public interface IAssessmentService
{
    Task<List<AssessmentDto>> GetAllAsync(CancellationToken ct = default);
    Task<AssessmentDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<AssessmentDto> CreateAsync(CreateAssessmentRequest request, string userId, CancellationToken ct = default);
    Task<AssessmentResponseDto> SubmitResponseAsync(SubmitResponseRequest request, string userId, CancellationToken ct = default);
    Task<List<AssessmentResponseDto>> GetResponsesAsync(Guid assessmentId, CancellationToken ct = default);
    Task<AssessmentDto> AssignReviewerAsync(Guid assessmentId, AssignReviewerRequest request, string userId, CancellationToken ct = default);
    Task<AssessmentDto> StartAsync(Guid assessmentId, string userId, CancellationToken ct = default);
    Task<AssessmentDto> SubmitForReviewAsync(Guid assessmentId, string userId, CancellationToken ct = default);
    Task<AssessmentDto> CloseAsync(Guid assessmentId, string userId, CancellationToken ct = default);
    Task<AssessmentDto> CancelAsync(Guid assessmentId, string userId, CancellationToken ct = default);
}
