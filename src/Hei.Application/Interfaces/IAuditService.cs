// src/Hei.Application/Interfaces/IAuditService.cs
using Hei.Application.DTOs.Audit;
using Hei.Domain.Enums;

namespace Hei.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(AuditAction action, string entityType, string entityId, string userId, string userName,
        string? oldValues = null, string? newValues = null, string? correlationId = null, string? ipAddress = null,
        CancellationToken ct = default);
    Task<List<AuditLogDto>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default);
    Task<List<AuditLogDto>> GetByUserAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct = default);
}
