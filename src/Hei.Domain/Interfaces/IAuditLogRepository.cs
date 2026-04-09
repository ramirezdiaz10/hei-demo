// src/Hei.Domain/Interfaces/IAuditLogRepository.cs
using Hei.Domain.Entities;
using Hei.Domain.Enums;

namespace Hei.Domain.Interfaces;

/// <summary>Repositorio especializado para registros de auditoría.</summary>
public interface IAuditLogRepository
{
    Task<AuditLog> AddAsync(AuditLog log, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetByUserAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetByActionAsync(AuditAction action, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetByCorrelationIdAsync(string correlationId, CancellationToken ct = default);
}
