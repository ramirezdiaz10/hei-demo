// src/Hei.Application/Services/CatalogService.cs
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;

namespace Hei.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly IRepository<HeiModel> _modelRepo;
    private readonly IRepository<HeiModelVersion> _versionRepo;
    private readonly IRepository<HeiDimension> _dimensionRepo;
    private readonly IRepository<HeiCriterion> _criterionRepo;
    private readonly IUnitOfWork _uow;
    private readonly IAuditService _audit;

    public CatalogService(
        IRepository<HeiModel> modelRepo,
        IRepository<HeiModelVersion> versionRepo,
        IRepository<HeiDimension> dimensionRepo,
        IRepository<HeiCriterion> criterionRepo,
        IUnitOfWork uow,
        IAuditService audit)
    {
        _modelRepo = modelRepo;
        _versionRepo = versionRepo;
        _dimensionRepo = dimensionRepo;
        _criterionRepo = criterionRepo;
        _uow = uow;
        _audit = audit;
    }

    public async Task<List<HeiModelDto>> GetModelsAsync(CancellationToken ct = default)
    {
        var models = await _modelRepo.GetAllAsync(ct);
        var result = new List<HeiModelDto>();
        foreach (var m in models.Where(x => !x.IsDeleted))
        {
            var versionCount = await _versionRepo.CountAsync(v => v.HeiModelId == m.Id && !v.IsDeleted, ct);
            result.Add(new HeiModelDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Code = m.Code,
                VersionCount = versionCount,
                CreatedAt = m.CreatedAt
            });
        }
        return result;
    }

    public async Task<HeiModelDto> GetModelByIdAsync(Guid id, CancellationToken ct = default)
    {
        var m = await _modelRepo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModel), id);
        var versionCount = await _versionRepo.CountAsync(v => v.HeiModelId == m.Id && !v.IsDeleted, ct);
        return new HeiModelDto
        {
            Id = m.Id, Name = m.Name, Description = m.Description,
            Code = m.Code, VersionCount = versionCount, CreatedAt = m.CreatedAt
        };
    }

    public async Task<HeiModelDto> CreateModelAsync(CreateHeiModelRequest request, string userId, CancellationToken ct = default)
    {
        var entity = new HeiModel
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Code = request.Code,
            CreatedBy = userId
        };
        await _modelRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Created, nameof(HeiModel), entity.Id.ToString(), userId, userId, ct: ct);
        return new HeiModelDto
        {
            Id = entity.Id, Name = entity.Name, Description = entity.Description,
            Code = entity.Code, VersionCount = 0, CreatedAt = entity.CreatedAt
        };
    }

    public async Task<List<HeiModelVersionDto>> GetVersionsAsync(Guid modelId, CancellationToken ct = default)
    {
        var versions = await _versionRepo.FindAsync(v => v.HeiModelId == modelId && !v.IsDeleted, ct);
        var result = new List<HeiModelVersionDto>();
        foreach (var v in versions)
        {
            var dimCount = await _dimensionRepo.CountAsync(d => d.HeiModelVersionId == v.Id && !d.IsDeleted, ct);
            result.Add(new HeiModelVersionDto
            {
                Id = v.Id, HeiModelId = v.HeiModelId, VersionNumber = v.VersionNumber,
                Status = v.Status.ToString(), PublishedAt = v.PublishedAt,
                ReleaseNotes = v.ReleaseNotes, DimensionCount = dimCount, CreatedAt = v.CreatedAt
            });
        }
        return result;
    }

    public async Task<HeiModelVersionDto> GetVersionByIdAsync(Guid id, CancellationToken ct = default)
    {
        var v = await _versionRepo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModelVersion), id);
        var dimCount = await _dimensionRepo.CountAsync(d => d.HeiModelVersionId == v.Id && !d.IsDeleted, ct);
        return new HeiModelVersionDto
        {
            Id = v.Id, HeiModelId = v.HeiModelId, VersionNumber = v.VersionNumber,
            Status = v.Status.ToString(), PublishedAt = v.PublishedAt,
            ReleaseNotes = v.ReleaseNotes, DimensionCount = dimCount, CreatedAt = v.CreatedAt
        };
    }

    public async Task<HeiModelVersionDto> CreateVersionAsync(CreateHeiModelVersionRequest request, string userId, CancellationToken ct = default)
    {
        _ = await _modelRepo.GetByIdAsync(request.HeiModelId, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModel), request.HeiModelId);

        var entity = new HeiModelVersion
        {
            Id = Guid.NewGuid(),
            HeiModelId = request.HeiModelId,
            VersionNumber = request.VersionNumber,
            ReleaseNotes = request.ReleaseNotes,
            Status = ModelVersionStatus.Draft,
            CreatedBy = userId
        };
        await _versionRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Created, nameof(HeiModelVersion), entity.Id.ToString(), userId, userId, ct: ct);
        return new HeiModelVersionDto
        {
            Id = entity.Id, HeiModelId = entity.HeiModelId, VersionNumber = entity.VersionNumber,
            Status = entity.Status.ToString(), CreatedAt = entity.CreatedAt
        };
    }

    public async Task<HeiModelVersionDto> PublishVersionAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var version = await _versionRepo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModelVersion), id);

        if (version.Status != ModelVersionStatus.Draft)
            throw new BusinessRuleException("VERSION_NOT_DRAFT", "Solo se pueden publicar versiones en estado Draft.");

        var dimCount = await _dimensionRepo.CountAsync(d => d.HeiModelVersionId == id && !d.IsDeleted, ct);
        if (dimCount == 0)
            throw new BusinessRuleException("NO_DIMENSIONS", "La versión debe tener al menos una dimensión para publicarse.");

        version.Status = ModelVersionStatus.Published;
        version.PublishedAt = DateTime.UtcNow;
        version.UpdatedBy = userId;
        version.UpdatedAt = DateTime.UtcNow;
        await _versionRepo.UpdateAsync(version, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Published, nameof(HeiModelVersion), id.ToString(), userId, userId, ct: ct);

        return new HeiModelVersionDto
        {
            Id = version.Id, HeiModelId = version.HeiModelId, VersionNumber = version.VersionNumber,
            Status = version.Status.ToString(), PublishedAt = version.PublishedAt,
            DimensionCount = dimCount, CreatedAt = version.CreatedAt
        };
    }

    public async Task<List<HeiDimensionDto>> GetDimensionsAsync(Guid versionId, CancellationToken ct = default)
    {
        var dims = await _dimensionRepo.FindAsync(d => d.HeiModelVersionId == versionId && !d.IsDeleted, ct);
        var result = new List<HeiDimensionDto>();
        foreach (var d in dims.OrderBy(x => x.SortOrder))
        {
            var critCount = await _criterionRepo.CountAsync(c => c.HeiDimensionId == d.Id && !c.IsDeleted, ct);
            result.Add(new HeiDimensionDto
            {
                Id = d.Id, HeiModelVersionId = d.HeiModelVersionId, Name = d.Name,
                Description = d.Description, Code = d.Code, SortOrder = d.SortOrder,
                Weight = d.Weight, CriteriaCount = critCount
            });
        }
        return result;
    }

    public async Task<HeiDimensionDto> CreateDimensionAsync(CreateHeiDimensionRequest request, string userId, CancellationToken ct = default)
    {
        var version = await _versionRepo.GetByIdAsync(request.HeiModelVersionId, ct)
            ?? throw new EntityNotFoundException(nameof(HeiModelVersion), request.HeiModelVersionId);

        if (version.Status != ModelVersionStatus.Draft)
            throw new BusinessRuleException("VERSION_NOT_DRAFT", "Solo se pueden agregar dimensiones a versiones en estado Draft.");

        var entity = new HeiDimension
        {
            Id = Guid.NewGuid(),
            HeiModelVersionId = request.HeiModelVersionId,
            Name = request.Name,
            Description = request.Description,
            Code = request.Code,
            SortOrder = request.SortOrder,
            Weight = request.Weight,
            CreatedBy = userId
        };
        await _dimensionRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return new HeiDimensionDto
        {
            Id = entity.Id, HeiModelVersionId = entity.HeiModelVersionId, Name = entity.Name,
            Description = entity.Description, Code = entity.Code, SortOrder = entity.SortOrder,
            Weight = entity.Weight, CriteriaCount = 0
        };
    }

    public async Task<List<HeiCriterionDto>> GetCriteriaAsync(Guid dimensionId, CancellationToken ct = default)
    {
        var criteria = await _criterionRepo.FindAsync(c => c.HeiDimensionId == dimensionId && !c.IsDeleted, ct);
        return criteria.OrderBy(c => c.SortOrder).Select(c => MapCriterion(c)).ToList();
    }

    public async Task<HeiCriterionDto> CreateCriterionAsync(CreateHeiCriterionRequest request, string userId, CancellationToken ct = default)
    {
        var dim = await _dimensionRepo.GetByIdAsync(request.HeiDimensionId, ct)
            ?? throw new EntityNotFoundException(nameof(HeiDimension), request.HeiDimensionId);

        var entity = new HeiCriterion
        {
            Id = Guid.NewGuid(),
            HeiDimensionId = request.HeiDimensionId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            Importance = Enum.Parse<CriterionImportance>(request.Importance),
            EvaluationMethod = Enum.Parse<EvaluationMethod>(request.EvaluationMethod),
            ResponseScale = Enum.Parse<ResponseScale>(request.ResponseScale),
            Weight = request.Weight,
            SortOrder = request.SortOrder,
            RequiresEvidence = request.RequiresEvidence,
            ImpactFactor = request.ImpactFactor,
            ProbabilityFactor = request.ProbabilityFactor,
            CreatedBy = userId
        };
        await _criterionRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return MapCriterion(entity);
    }

    private static HeiCriterionDto MapCriterion(HeiCriterion c) => new()
    {
        Id = c.Id, HeiDimensionId = c.HeiDimensionId, Code = c.Code, Name = c.Name,
        Description = c.Description, Importance = c.Importance.ToString(),
        EvaluationMethod = c.EvaluationMethod.ToString(), ResponseScale = c.ResponseScale.ToString(),
        Weight = c.Weight, SortOrder = c.SortOrder, RequiresEvidence = c.RequiresEvidence,
        ImpactFactor = c.ImpactFactor, ProbabilityFactor = c.ProbabilityFactor
    };
}
