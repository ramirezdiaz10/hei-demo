// src/Hei.Application/Services/ScoringService.cs
using Hei.Application.DTOs.Scoring;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;
using Hei.Domain.Services;

namespace Hei.Application.Services;

public class ScoringService : IScoringService
{
    private readonly IRepository<Assessment> _assessmentRepo;
    private readonly IRepository<AssessmentResponse> _responseRepo;
    private readonly IRepository<HeiDimension> _dimensionRepo;
    private readonly IRepository<HeiCriterion> _criterionRepo;
    private readonly IRepository<AssessmentScore> _scoreRepo;
    private readonly IRepository<AssessmentDimensionScore> _dimScoreRepo;
    private readonly IUnitOfWork _uow;
    private readonly IAuditService _audit;

    public ScoringService(
        IRepository<Assessment> assessmentRepo,
        IRepository<AssessmentResponse> responseRepo,
        IRepository<HeiDimension> dimensionRepo,
        IRepository<HeiCriterion> criterionRepo,
        IRepository<AssessmentScore> scoreRepo,
        IRepository<AssessmentDimensionScore> dimScoreRepo,
        IUnitOfWork uow,
        IAuditService audit)
    {
        _assessmentRepo = assessmentRepo;
        _responseRepo = responseRepo;
        _dimensionRepo = dimensionRepo;
        _criterionRepo = criterionRepo;
        _scoreRepo = scoreRepo;
        _dimScoreRepo = dimScoreRepo;
        _uow = uow;
        _audit = audit;
    }

    public async Task<AssessmentScoreDto> CalculateAsync(Guid assessmentId, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        var dimensions = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == assessment.HeiModelVersionId && !d.IsDeleted, ct);
        var responses = await _responseRepo.FindAsync(r => r.AssessmentId == assessmentId && !r.IsDeleted, ct);
        var responseMap = responses.ToDictionary(r => r.HeiCriterionId);

        // Eliminar score anterior si existe
        var existingScores = await _scoreRepo.FindAsync(s => s.AssessmentId == assessmentId && !s.IsDeleted, ct);
        foreach (var es in existingScores)
        {
            es.IsDeleted = true;
            await _scoreRepo.UpdateAsync(es, ct);
        }

        var dimensionScoreData = new List<(decimal DimensionScore, decimal DimensionWeight)>();
        var gateData = new List<(HeiCriterion Criterion, decimal NormalizedScore)>();
        var riskData = new List<(decimal NormalizedScore, decimal ImpactFactor, decimal ProbabilityFactor)>();
        var dimScoreEntities = new List<AssessmentDimensionScore>();

        var scoreId = Guid.NewGuid();

        foreach (var dimension in dimensions.OrderBy(d => d.SortOrder))
        {
            var criteria = await _criterionRepo.FindAsync(c => c.HeiDimensionId == dimension.Id && !c.IsDeleted, ct);
            var criterionScores = new List<(decimal NormalizedScore, decimal Weight)>();
            var evaluatedCount = 0;

            foreach (var criterion in criteria)
            {
                if (responseMap.TryGetValue(criterion.Id, out var response))
                {
                    criterionScores.Add((response.NormalizedValue, criterion.Weight));
                    evaluatedCount++;

                    // Recopilar datos de gates
                    if (criterion.Importance == CriterionImportance.Gate)
                        gateData.Add((criterion, response.NormalizedValue));

                    // Recopilar datos de riesgo
                    riskData.Add((response.NormalizedValue, criterion.ImpactFactor, criterion.ProbabilityFactor));
                }
            }

            var dimScore = ScoringEngine.CalculateDimensionScore(criterionScores);
            dimensionScoreData.Add((dimScore, dimension.Weight));

            dimScoreEntities.Add(new AssessmentDimensionScore
            {
                Id = Guid.NewGuid(),
                AssessmentScoreId = scoreId,
                HeiDimensionId = dimension.Id,
                DimensionScore = Math.Round(dimScore, 2),
                WeightUsed = dimension.Weight,
                CriteriaEvaluatedCount = evaluatedCount,
                CriteriaTotalCount = criteria.Count,
                CreatedBy = userId
            });
        }

        var globalScore = ScoringEngine.CalculateGlobalScore(dimensionScoreData);
        var failedGates = ScoringEngine.GetFailedGates(gateData);
        var classification = ScoringEngine.Classify(globalScore, failedGates.Count);
        var riskIndex = ScoringEngine.CalculateRiskIndex(riskData);
        var riskLevel = ScoringEngine.ClassifyRisk(riskIndex);

        var scoreEntity = new AssessmentScore
        {
            Id = scoreId,
            AssessmentId = assessmentId,
            GlobalScore = Math.Round(globalScore, 2),
            Classification = classification,
            GatesFailedCount = failedGates.Count,
            FailedGatesCodes = string.Join(",", failedGates),
            RiskIndex = Math.Round(riskIndex, 2),
            RiskLevel = riskLevel,
            CalculatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        await _scoreRepo.AddAsync(scoreEntity, ct);
        foreach (var ds in dimScoreEntities)
            await _dimScoreRepo.AddAsync(ds, ct);

        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.ScoreCalculated, nameof(AssessmentScore), scoreId.ToString(), userId, userId, ct: ct);

        return MapScore(scoreEntity, dimScoreEntities, dimensions.ToList());
    }

    public async Task<AssessmentScoreDto?> GetByAssessmentAsync(Guid assessmentId, CancellationToken ct = default)
    {
        var scores = await _scoreRepo.FindAsync(s => s.AssessmentId == assessmentId && !s.IsDeleted, ct);
        var score = scores.OrderByDescending(s => s.CalculatedAt).FirstOrDefault();
        if (score == null) return null;

        var dimScores = await _dimScoreRepo.FindAsync(ds => ds.AssessmentScoreId == score.Id && !ds.IsDeleted, ct);
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct);
        var dimensions = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == assessment!.HeiModelVersionId && !d.IsDeleted, ct);

        return MapScore(score, dimScores.ToList(), dimensions.ToList());
    }

    private static AssessmentScoreDto MapScore(AssessmentScore score, IList<AssessmentDimensionScore> dimScores, IList<HeiDimension> dimensions)
    {
        var dimMap = dimensions.ToDictionary(d => d.Id);
        return new AssessmentScoreDto
        {
            Id = score.Id,
            AssessmentId = score.AssessmentId,
            GlobalScore = score.GlobalScore,
            Classification = score.Classification.ToString(),
            GatesFailedCount = score.GatesFailedCount,
            FailedGatesCodes = string.IsNullOrEmpty(score.FailedGatesCodes) ? new() : score.FailedGatesCodes.Split(',').ToList(),
            RiskIndex = score.RiskIndex,
            RiskLevel = score.RiskLevel.ToString(),
            CalculatedAt = score.CalculatedAt,
            DimensionScores = dimScores.Select(ds => new DimensionScoreDto
            {
                HeiDimensionId = ds.HeiDimensionId,
                DimensionName = dimMap.TryGetValue(ds.HeiDimensionId, out var dim) ? dim.Name : "",
                DimensionCode = dim?.Code ?? "",
                DimensionScore = ds.DimensionScore,
                WeightUsed = ds.WeightUsed,
                CriteriaEvaluatedCount = ds.CriteriaEvaluatedCount,
                CriteriaTotalCount = ds.CriteriaTotalCount
            }).ToList()
        };
    }
}
