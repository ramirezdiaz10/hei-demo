// src/Hei.Application/Services/SolutionService.cs
using Hei.Application.DTOs.Solutions;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;

namespace Hei.Application.Services;

public class SolutionService : ISolutionService
{
    private readonly IRepository<Solution> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IAuditService _audit;

    public SolutionService(IRepository<Solution> repo, IUnitOfWork uow, IAuditService audit)
    {
        _repo = repo;
        _uow = uow;
        _audit = audit;
    }

    public async Task<List<SolutionDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await _repo.GetAllAsync(ct);
        return all.Where(s => !s.IsDeleted).Select(s => Map(s)).ToList();
    }

    public async Task<SolutionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var s = await _repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Solution), id);
        return Map(s);
    }

    public async Task<SolutionDto> CreateAsync(CreateSolutionRequest request, string userId, CancellationToken ct = default)
    {
        var entity = new Solution
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Vendor = request.Vendor,
            Version = request.Version,
            Description = request.Description,
            WebsiteUrl = request.WebsiteUrl,
            LicenseType = request.LicenseType,
            CreatedBy = userId
        };
        await _repo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Created, nameof(Solution), entity.Id.ToString(), userId, userId, ct: ct);
        return Map(entity);
    }

    public async Task<SolutionDto> UpdateAsync(Guid id, UpdateSolutionRequest request, string userId, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Solution), id);

        entity.Name = request.Name;
        entity.Vendor = request.Vendor;
        entity.Version = request.Version;
        entity.Description = request.Description;
        entity.WebsiteUrl = request.WebsiteUrl;
        entity.LicenseType = request.LicenseType;
        entity.UpdatedBy = userId;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Updated, nameof(Solution), entity.Id.ToString(), userId, userId, ct: ct);
        return Map(entity);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Solution), id);

        entity.IsDeleted = true;
        entity.UpdatedBy = userId;
        entity.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Deleted, nameof(Solution), id.ToString(), userId, userId, ct: ct);
    }

    private static SolutionDto Map(Solution s) => new()
    {
        Id = s.Id, Name = s.Name, Vendor = s.Vendor, Version = s.Version,
        Description = s.Description, WebsiteUrl = s.WebsiteUrl, LicenseType = s.LicenseType,
        AssessmentCount = s.Assessments?.Count(a => !a.IsDeleted) ?? 0, CreatedAt = s.CreatedAt
    };
}
