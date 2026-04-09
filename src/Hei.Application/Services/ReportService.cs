// src/Hei.Application/Services/ReportService.cs
using Hei.Application.DTOs.Reports;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;

namespace Hei.Application.Services;

public class ReportService : IReportService
{
    private readonly IRepository<Assessment> _assessmentRepo;
    private readonly IRepository<AssessmentResponse> _responseRepo;
    private readonly IRepository<HeiModelVersion> _versionRepo;
    private readonly IRepository<HeiModel> _modelRepo;
    private readonly IRepository<HeiDimension> _dimensionRepo;
    private readonly IRepository<HeiCriterion> _criterionRepo;
    private readonly IRepository<Solution> _solutionRepo;
    private readonly IRepository<AssessmentScore> _scoreRepo;
    private readonly IRepository<AssessmentDimensionScore> _dimScoreRepo;
    private readonly IRepository<Recommendation> _recommendationRepo;
    private readonly IRepository<EvidenceItem> _evidenceRepo;

    public ReportService(
        IRepository<Assessment> assessmentRepo,
        IRepository<AssessmentResponse> responseRepo,
        IRepository<HeiModelVersion> versionRepo,
        IRepository<HeiModel> modelRepo,
        IRepository<HeiDimension> dimensionRepo,
        IRepository<HeiCriterion> criterionRepo,
        IRepository<Solution> solutionRepo,
        IRepository<AssessmentScore> scoreRepo,
        IRepository<AssessmentDimensionScore> dimScoreRepo,
        IRepository<Recommendation> recommendationRepo,
        IRepository<EvidenceItem> evidenceRepo)
    {
        _assessmentRepo = assessmentRepo;
        _responseRepo = responseRepo;
        _versionRepo = versionRepo;
        _modelRepo = modelRepo;
        _dimensionRepo = dimensionRepo;
        _criterionRepo = criterionRepo;
        _solutionRepo = solutionRepo;
        _scoreRepo = scoreRepo;
        _dimScoreRepo = dimScoreRepo;
        _recommendationRepo = recommendationRepo;
        _evidenceRepo = evidenceRepo;
    }

    public async Task<AssessmentReportDto> GenerateReportAsync(Guid assessmentId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);
        var solution = await _solutionRepo.GetByIdAsync(assessment.SolutionId, ct);
        var version = await _versionRepo.GetByIdAsync(assessment.HeiModelVersionId, ct);
        var model = version != null ? await _modelRepo.GetByIdAsync(version.HeiModelId, ct) : null;

        var scores = await _scoreRepo.FindAsync(s => s.AssessmentId == assessmentId && !s.IsDeleted, ct);
        var score = scores.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
        var responses = await _responseRepo.FindAsync(r => r.AssessmentId == assessmentId && !r.IsDeleted, ct);
        var responseMap = responses.ToDictionary(r => r.HeiCriterionId);
        var dimensions = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == assessment.HeiModelVersionId && !d.IsDeleted, ct);
        var recommendations = await _recommendationRepo.FindAsync(r => r.AssessmentId == assessmentId && !r.IsDeleted, ct);

        var failedGates = score != null && !string.IsNullOrEmpty(score.FailedGatesCodes)
            ? score.FailedGatesCodes.Split(',').ToList() : new List<string>();

        var dimReports = new List<DimensionReportDto>();
        foreach (var dim in dimensions.OrderBy(d => d.SortOrder))
        {
            var criteria = await _criterionRepo.FindAsync(c => c.HeiDimensionId == dim.Id && !c.IsDeleted, ct);
            var dimScores = score != null
                ? await _dimScoreRepo.FindAsync(ds => ds.AssessmentScoreId == score.Id && ds.HeiDimensionId == dim.Id && !ds.IsDeleted, ct)
                : new List<AssessmentDimensionScore>();
            var dimScoreVal = dimScores.FirstOrDefault()?.DimensionScore ?? 0;

            var critReports = new List<CriterionReportDto>();
            foreach (var crit in criteria.OrderBy(c => c.SortOrder))
            {
                responseMap.TryGetValue(crit.Id, out var resp);
                var evidenceCount = resp != null
                    ? await _evidenceRepo.CountAsync(e => e.AssessmentResponseId == resp.Id && !e.IsDeleted, ct)
                    : 0;

                critReports.Add(new CriterionReportDto
                {
                    Code = crit.Code, Name = crit.Name,
                    Importance = crit.Importance.ToString(),
                    RawValue = resp?.RawValue ?? 0, NormalizedValue = resp?.NormalizedValue ?? 0,
                    Weight = crit.Weight, Justification = resp?.Justification,
                    EvidenceCount = evidenceCount,
                    IsGateFailed = failedGates.Contains(crit.Code)
                });
            }

            dimReports.Add(new DimensionReportDto
            {
                Code = dim.Code, Name = dim.Name,
                Score = dimScoreVal, Weight = dim.Weight,
                Criteria = critReports
            });
        }

        var recReports = new List<RecommendationReportDto>();
        foreach (var rec in recommendations)
        {
            string? critCode = null;
            if (rec.HeiCriterionId.HasValue)
            {
                var crit = await _criterionRepo.GetByIdAsync(rec.HeiCriterionId.Value, ct);
                critCode = crit?.Code;
            }
            recReports.Add(new RecommendationReportDto
            {
                Title = rec.Title, Description = rec.Description,
                Priority = rec.Priority.ToString(), CriterionCode = critCode
            });
        }

        return new AssessmentReportDto
        {
            AssessmentId = assessment.Id, AssessmentTitle = assessment.Title,
            SolutionName = solution?.Name ?? "", SolutionVendor = solution?.Vendor ?? "",
            HeiModelName = model?.Name ?? "", HeiVersionNumber = version?.VersionNumber ?? "",
            Status = assessment.Status.ToString(), EvaluatorId = assessment.EvaluatorId,
            ReviewerId = assessment.ReviewerId, ClosedAt = assessment.ClosedAt,
            GlobalScore = score?.GlobalScore ?? 0, Classification = score?.Classification.ToString() ?? "",
            GatesFailedCount = score?.GatesFailedCount ?? 0, FailedGatesCodes = failedGates,
            RiskIndex = score?.RiskIndex ?? 0, RiskLevel = score?.RiskLevel.ToString() ?? "",
            Dimensions = dimReports, Recommendations = recReports
        };
    }
}
