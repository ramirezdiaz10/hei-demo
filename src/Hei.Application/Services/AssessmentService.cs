// src/Hei.Application/Services/AssessmentService.cs
using System.Text.Json;
using Hei.Application.DTOs.Assessments;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;
using Hei.Domain.ValueObjects;

namespace Hei.Application.Services;

public class AssessmentService : IAssessmentService
{
    private readonly IRepository<Assessment> _assessmentRepo;
    private readonly IRepository<AssessmentResponse> _responseRepo;
    private readonly IRepository<HeiModelVersion> _versionRepo;
    private readonly IRepository<HeiCriterion> _criterionRepo;
    private readonly IRepository<HeiDimension> _dimensionRepo;
    private readonly IRepository<Solution> _solutionRepo;
    private readonly IRepository<EvidenceItem> _evidenceRepo;
    private readonly IRepository<AssessmentScore> _scoreRepo;
    private readonly IUnitOfWork _uow;
    private readonly IAuditService _audit;

    public AssessmentService(
        IRepository<Assessment> assessmentRepo,
        IRepository<AssessmentResponse> responseRepo,
        IRepository<HeiModelVersion> versionRepo,
        IRepository<HeiCriterion> criterionRepo,
        IRepository<HeiDimension> dimensionRepo,
        IRepository<Solution> solutionRepo,
        IRepository<EvidenceItem> evidenceRepo,
        IRepository<AssessmentScore> scoreRepo,
        IUnitOfWork uow,
        IAuditService audit)
    {
        _assessmentRepo = assessmentRepo;
        _responseRepo = responseRepo;
        _versionRepo = versionRepo;
        _criterionRepo = criterionRepo;
        _dimensionRepo = dimensionRepo;
        _solutionRepo = solutionRepo;
        _evidenceRepo = evidenceRepo;
        _scoreRepo = scoreRepo;
        _uow = uow;
        _audit = audit;
    }

    public async Task<List<AssessmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await _assessmentRepo.GetAllAsync(ct);
        var result = new List<AssessmentDto>();
        foreach (var a in all.Where(x => !x.IsDeleted))
        {
            result.Add(await MapAsync(a, ct));
        }
        return result;
    }

    public async Task<AssessmentDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _assessmentRepo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), id);
        return await MapAsync(a, ct);
    }

    public async Task<AssessmentDto> CreateAsync(CreateAssessmentRequest request, string userId, CancellationToken ct = default)
    {
        var version = await _versionRepo.GetByIdAsync(request.HeiModelVersionId, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModelVersion), request.HeiModelVersionId);
        if (version.Status != ModelVersionStatus.Published)
            throw new BusinessRuleException("VERSION_NOT_PUBLISHED", "La versión del modelo HEI debe estar publicada.");

        _ = await _solutionRepo.GetByIdAsync(request.SolutionId, ct)
            ?? throw new EntityNotFoundException(nameof(Solution), request.SolutionId);

        var entity = new Assessment
        {
            Id = Guid.NewGuid(),
            SolutionId = request.SolutionId,
            HeiModelVersionId = request.HeiModelVersionId,
            Title = request.Title,
            Status = AssessmentStatus.Draft,
            EvaluatorId = userId,
            CreatedBy = userId
        };
        await _assessmentRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Created, nameof(Assessment), entity.Id.ToString(), userId, userId, ct: ct);
        return await MapAsync(entity, ct);
    }

    public async Task<AssessmentResponseDto> SubmitResponseAsync(SubmitResponseRequest request, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(request.AssessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), request.AssessmentId);

        if (assessment.Status != AssessmentStatus.InProgress)
            throw new BusinessRuleException("ASSESSMENT_NOT_IN_PROGRESS", "La evaluación debe estar en progreso para responder criterios.");

        var criterion = await _criterionRepo.GetByIdAsync(request.HeiCriterionId, ct)
            ?? throw new EntityNotFoundException(nameof(HeiCriterion), request.HeiCriterionId);

        var normalizedValue = Score.Normalize(request.RawValue, criterion.ResponseScale);

        // Verificar si ya existe respuesta y actualizarla
        var existing = (await _responseRepo.FindAsync(
            r => r.AssessmentId == request.AssessmentId && r.HeiCriterionId == request.HeiCriterionId && !r.IsDeleted, ct))
            .FirstOrDefault();

        if (existing != null)
        {
            existing.RawValue = request.RawValue;
            existing.NormalizedValue = normalizedValue;
            existing.Justification = request.Justification;
            existing.Notes = request.Notes;
            existing.RespondedAt = DateTime.UtcNow;
            existing.UpdatedBy = userId;
            existing.UpdatedAt = DateTime.UtcNow;
            await _responseRepo.UpdateAsync(existing, ct);
            await _uow.SaveChangesAsync(ct);
            return MapResponse(existing, criterion);
        }

        var entity = new AssessmentResponse
        {
            Id = Guid.NewGuid(),
            AssessmentId = request.AssessmentId,
            HeiCriterionId = request.HeiCriterionId,
            RawValue = request.RawValue,
            NormalizedValue = normalizedValue,
            Justification = request.Justification,
            Notes = request.Notes,
            CreatedBy = userId
        };
        await _responseRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return MapResponse(entity, criterion);
    }

    public async Task<List<AssessmentResponseDto>> GetResponsesAsync(Guid assessmentId, CancellationToken ct = default)
    {
        var responses = await _responseRepo.FindAsync(r => r.AssessmentId == assessmentId && !r.IsDeleted, ct);
        var result = new List<AssessmentResponseDto>();
        foreach (var r in responses)
        {
            var criterion = await _criterionRepo.GetByIdAsync(r.HeiCriterionId, ct);
            result.Add(MapResponse(r, criterion!));
        }
        return result;
    }

    public async Task<AssessmentDto> AssignReviewerAsync(Guid assessmentId, AssignReviewerRequest request, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        if (request.ReviewerId == assessment.EvaluatorId)
            throw new BusinessRuleException("SAME_EVALUATOR_REVIEWER", "El revisor debe ser distinto al evaluador.");

        assessment.ReviewerId = request.ReviewerId;
        assessment.UpdatedBy = userId;
        assessment.UpdatedAt = DateTime.UtcNow;
        await _assessmentRepo.UpdateAsync(assessment, ct);
        await _uow.SaveChangesAsync(ct);
        return await MapAsync(assessment, ct);
    }

    public async Task<AssessmentDto> StartAsync(Guid assessmentId, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        if (assessment.Status != AssessmentStatus.Draft)
            throw new BusinessRuleException("INVALID_STATUS", "Solo se puede iniciar una evaluación en estado Draft.");

        assessment.Status = AssessmentStatus.InProgress;
        assessment.StartedAt = DateTime.UtcNow;
        assessment.UpdatedBy = userId;
        assessment.UpdatedAt = DateTime.UtcNow;
        await _assessmentRepo.UpdateAsync(assessment, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.StatusChanged, nameof(Assessment), assessmentId.ToString(), userId, userId,
            newValues: AssessmentStatus.InProgress.ToString(), ct: ct);
        return await MapAsync(assessment, ct);
    }

    public async Task<AssessmentDto> SubmitForReviewAsync(Guid assessmentId, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        if (assessment.Status != AssessmentStatus.InProgress)
            throw new BusinessRuleException("INVALID_STATUS", "Solo se puede enviar a revisión una evaluación en progreso.");

        assessment.Status = AssessmentStatus.UnderReview;
        assessment.UpdatedBy = userId;
        assessment.UpdatedAt = DateTime.UtcNow;
        await _assessmentRepo.UpdateAsync(assessment, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.StatusChanged, nameof(Assessment), assessmentId.ToString(), userId, userId,
            newValues: AssessmentStatus.UnderReview.ToString(), ct: ct);
        return await MapAsync(assessment, ct);
    }

    public async Task<AssessmentDto> CloseAsync(Guid assessmentId, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        // Validar reglas de cierre
        var violations = await ValidateClosureRulesAsync(assessment, ct);
        if (violations.Count > 0)
            throw new AssessmentClosureException(violations);

        assessment.Status = AssessmentStatus.Closed;
        assessment.ClosedAt = DateTime.UtcNow;
        assessment.UpdatedBy = userId;
        assessment.UpdatedAt = DateTime.UtcNow;

        // Generar snapshot congelado
        var responses = await _responseRepo.FindAsync(r => r.AssessmentId == assessmentId && !r.IsDeleted, ct);
        var score = (await _scoreRepo.FindAsync(s => s.AssessmentId == assessmentId && !s.IsDeleted, ct)).FirstOrDefault();
        assessment.ClosedSnapshot = JsonSerializer.Serialize(new
        {
            Assessment = new { assessment.Id, assessment.Title, assessment.Status, assessment.EvaluatorId, assessment.ReviewerId },
            Responses = responses.Select(r => new { r.HeiCriterionId, r.RawValue, r.NormalizedValue, r.Justification }),
            Score = score != null ? new { score.GlobalScore, score.Classification, score.GatesFailedCount, score.RiskIndex, score.RiskLevel } : null
        });

        await _assessmentRepo.UpdateAsync(assessment, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Closed, nameof(Assessment), assessmentId.ToString(), userId, userId, ct: ct);
        return await MapAsync(assessment, ct);
    }

    public async Task<AssessmentDto> CancelAsync(Guid assessmentId, string userId, CancellationToken ct = default)
    {
        var assessment = await _assessmentRepo.GetByIdAsync(assessmentId, ct)
            ?? throw new EntityNotFoundException(nameof(Assessment), assessmentId);

        if (assessment.Status == AssessmentStatus.Closed)
            throw new BusinessRuleException("ALREADY_CLOSED", "No se puede cancelar una evaluación cerrada.");

        assessment.Status = AssessmentStatus.Cancelled;
        assessment.UpdatedBy = userId;
        assessment.UpdatedAt = DateTime.UtcNow;
        await _assessmentRepo.UpdateAsync(assessment, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.StatusChanged, nameof(Assessment), assessmentId.ToString(), userId, userId,
            newValues: AssessmentStatus.Cancelled.ToString(), ct: ct);
        return await MapAsync(assessment, ct);
    }

    private async Task<List<string>> ValidateClosureRulesAsync(Assessment assessment, CancellationToken ct)
    {
        var violations = new List<string>();

        // 1. Verificar que la versión HEI está publicada
        var version = await _versionRepo.GetByIdAsync(assessment.HeiModelVersionId, ct);
        if (version?.Status != ModelVersionStatus.Published)
            violations.Add("La versión del modelo HEI debe estar publicada.");

        // 2. Evaluador y revisor deben ser distintos
        if (string.IsNullOrEmpty(assessment.ReviewerId))
            violations.Add("Debe asignarse un revisor.");
        else if (assessment.ReviewerId == assessment.EvaluatorId)
            violations.Add("El evaluador y el revisor deben ser personas distintas.");

        // 3. Obtener todos los criterios de la versión
        var dimensions = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == assessment.HeiModelVersionId && !d.IsDeleted, ct);
        var allCriteria = new List<HeiCriterion>();
        foreach (var dim in dimensions)
        {
            var criteria = await _criterionRepo.FindAsync(c => c.HeiDimensionId == dim.Id && !c.IsDeleted, ct);
            allCriteria.AddRange(criteria);
        }

        var responses = await _responseRepo.FindAsync(r => r.AssessmentId == assessment.Id && !r.IsDeleted, ct);
        var responseMap = responses.ToDictionary(r => r.HeiCriterionId);

        foreach (var criterion in allCriteria)
        {
            // 4. Todos los criterios obligatorios deben tener respuesta
            if (criterion.Importance != CriterionImportance.Desirable && !responseMap.ContainsKey(criterion.Id))
                violations.Add($"El criterio obligatorio {criterion.Code} no tiene respuesta.");

            // 5. Criterios que requieren evidencia deben tener al menos una
            if (criterion.RequiresEvidence && responseMap.TryGetValue(criterion.Id, out var response))
            {
                var evidenceCount = await _evidenceRepo.CountAsync(e => e.AssessmentResponseId == response.Id && !e.IsDeleted, ct);
                if (evidenceCount == 0)
                    violations.Add($"El criterio {criterion.Code} requiere evidencia pero no tiene ninguna.");

                // 6. Toda evidencia de archivo debe tener hash
                var evidence = await _evidenceRepo.FindAsync(e => e.AssessmentResponseId == response.Id && !e.IsDeleted, ct);
                foreach (var ev in evidence)
                {
                    if (string.IsNullOrEmpty(ev.HashValue))
                        violations.Add($"La evidencia '{ev.FileName}' del criterio {criterion.Code} no tiene hash.");
                }
            }
        }

        // 7. El cálculo debe estar actualizado
        var score = (await _scoreRepo.FindAsync(s => s.AssessmentId == assessment.Id && !s.IsDeleted, ct)).FirstOrDefault();
        if (score == null)
            violations.Add("Debe calcularse el puntaje antes de cerrar la evaluación.");

        return violations;
    }

    private async Task<AssessmentDto> MapAsync(Assessment a, CancellationToken ct)
    {
        var solution = await _solutionRepo.GetByIdAsync(a.SolutionId, ct);
        var version = await _versionRepo.GetByIdAsync(a.HeiModelVersionId, ct);
        var responseCount = await _responseRepo.CountAsync(r => r.AssessmentId == a.Id && !r.IsDeleted, ct);

        var dimensions = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == a.HeiModelVersionId && !d.IsDeleted, ct);
        var totalCriteria = 0;
        foreach (var dim in dimensions)
        {
            totalCriteria += await _criterionRepo.CountAsync(c => c.HeiDimensionId == dim.Id && !c.IsDeleted, ct);
        }

        return new AssessmentDto
        {
            Id = a.Id,
            SolutionId = a.SolutionId,
            SolutionName = solution?.Name ?? "",
            HeiModelVersionId = a.HeiModelVersionId,
            HeiModelVersionNumber = version?.VersionNumber ?? "",
            Title = a.Title,
            Status = a.Status.ToString(),
            EvaluatorId = a.EvaluatorId,
            ReviewerId = a.ReviewerId,
            StartedAt = a.StartedAt,
            ClosedAt = a.ClosedAt,
            ResponseCount = responseCount,
            TotalCriteriaCount = totalCriteria,
            CreatedAt = a.CreatedAt
        };
    }

    private static AssessmentResponseDto MapResponse(AssessmentResponse r, HeiCriterion c) => new()
    {
        Id = r.Id, AssessmentId = r.AssessmentId, HeiCriterionId = r.HeiCriterionId,
        CriterionCode = c.Code, CriterionName = c.Name,
        RawValue = r.RawValue, NormalizedValue = r.NormalizedValue,
        Justification = r.Justification, Notes = r.Notes,
        RespondedAt = r.RespondedAt,
        EvidenceCount = r.EvidenceItems?.Count(e => !e.IsDeleted) ?? 0
    };
}
