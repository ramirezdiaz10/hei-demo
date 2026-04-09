// src/Hei.Application/Services/EvidenceService.cs
using Hei.Application.DTOs.Evidence;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;
using Hei.Domain.ValueObjects;

namespace Hei.Application.Services;

public class EvidenceService : IEvidenceService
{
    private readonly IRepository<EvidenceItem> _evidenceRepo;
    private readonly IRepository<AssessmentResponse> _responseRepo;
    private readonly IFileStorageService _fileStorage;
    private readonly IUnitOfWork _uow;
    private readonly IAuditService _audit;

    public EvidenceService(
        IRepository<EvidenceItem> evidenceRepo,
        IRepository<AssessmentResponse> responseRepo,
        IFileStorageService fileStorage,
        IUnitOfWork uow,
        IAuditService audit)
    {
        _evidenceRepo = evidenceRepo;
        _responseRepo = responseRepo;
        _fileStorage = fileStorage;
        _uow = uow;
        _audit = audit;
    }

    public async Task<EvidenceItemDto> UploadAsync(UploadEvidenceRequest request, Stream fileStream, string fileName,
        string contentType, long fileSize, string userId, CancellationToken ct = default)
    {
        _ = await _responseRepo.GetByIdAsync(request.AssessmentResponseId, ct)
            ?? throw new EntityNotFoundException(nameof(AssessmentResponse), request.AssessmentResponseId);

        // Calcular hash antes de almacenar
        using var memStream = new MemoryStream();
        await fileStream.CopyToAsync(memStream, ct);
        var fileBytes = memStream.ToArray();
        var hash = HashValue.ComputeFromBytes(fileBytes);

        // Almacenar archivo
        memStream.Position = 0;
        var storagePath = await _fileStorage.SaveAsync(memStream, fileName, "evidence", ct);

        var entity = new EvidenceItem
        {
            Id = Guid.NewGuid(),
            AssessmentResponseId = request.AssessmentResponseId,
            FileName = fileName,
            StoragePath = storagePath,
            ContentType = contentType,
            FileSizeBytes = fileSize,
            EvidenceType = Enum.Parse<EvidenceType>(request.EvidenceType),
            HashAlgorithm = hash.Algorithm,
            HashValue = hash.Value,
            Description = request.Description,
            CreatedBy = userId
        };

        await _evidenceRepo.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.EvidenceUploaded, nameof(EvidenceItem), entity.Id.ToString(), userId, userId, ct: ct);

        return Map(entity);
    }

    public async Task<List<EvidenceItemDto>> GetByResponseAsync(Guid responseId, CancellationToken ct = default)
    {
        var items = await _evidenceRepo.FindAsync(e => e.AssessmentResponseId == responseId && !e.IsDeleted, ct);
        return items.Select(Map).ToList();
    }

    public async Task<(Stream Stream, string FileName, string ContentType)> DownloadAsync(Guid evidenceId, CancellationToken ct = default)
    {
        var item = await _evidenceRepo.GetByIdAsync(evidenceId, ct)
            ?? throw new EntityNotFoundException(nameof(EvidenceItem), evidenceId);

        var stream = await _fileStorage.GetAsync(item.StoragePath, ct);
        return (stream, item.FileName, item.ContentType);
    }

    public async Task DeleteAsync(Guid evidenceId, string userId, CancellationToken ct = default)
    {
        var item = await _evidenceRepo.GetByIdAsync(evidenceId, ct)
            ?? throw new EntityNotFoundException(nameof(EvidenceItem), evidenceId);

        item.IsDeleted = true;
        item.UpdatedBy = userId;
        item.UpdatedAt = DateTime.UtcNow;
        await _evidenceRepo.UpdateAsync(item, ct);
        await _uow.SaveChangesAsync(ct);
        await _audit.LogAsync(AuditAction.Deleted, nameof(EvidenceItem), evidenceId.ToString(), userId, userId, ct: ct);
    }

    private static EvidenceItemDto Map(EvidenceItem e) => new()
    {
        Id = e.Id, AssessmentResponseId = e.AssessmentResponseId, FileName = e.FileName,
        ContentType = e.ContentType, FileSizeBytes = e.FileSizeBytes,
        EvidenceType = e.EvidenceType.ToString(), HashAlgorithm = e.HashAlgorithm,
        HashValue = e.HashValue, Description = e.Description, CreatedAt = e.CreatedAt,
        VersionCount = e.Versions?.Count ?? 0
    };
}
