// src/Hei.Application/Interfaces/IEvidenceService.cs
using Hei.Application.DTOs.Evidence;

namespace Hei.Application.Interfaces;

public interface IEvidenceService
{
    Task<EvidenceItemDto> UploadAsync(UploadEvidenceRequest request, Stream fileStream, string fileName, string contentType, long fileSize, string userId, CancellationToken ct = default);
    Task<List<EvidenceItemDto>> GetByResponseAsync(Guid responseId, CancellationToken ct = default);
    Task<(Stream Stream, string FileName, string ContentType)> DownloadAsync(Guid evidenceId, CancellationToken ct = default);
    Task DeleteAsync(Guid evidenceId, string userId, CancellationToken ct = default);
}
