// src/Hei.Application/Services/AuditService.cs
using Hei.Application.DTOs.Audit;
using Hei.Application.Interfaces;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Interfaces;

namespace Hei.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _repo;

    public AuditService(IAuditLogRepository repo)
    {
        _repo = repo;
    }

    public async Task LogAsync(AuditAction action, string entityType, string entityId, string userId, string userName,
        string? oldValues = null, string? newValues = null, string? correlationId = null, string? ipAddress = null,
        CancellationToken ct = default)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            UserId = userId,
            UserName = userName,
            Timestamp = DateTime.UtcNow,
            OldValues = oldValues,
            NewValues = newValues,
            CorrelationId = correlationId,
            IpAddress = ipAddress
        };
        await _repo.AddAsync(log, ct);
    }

    public async Task<List<AuditLogDto>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default)
    {
        var logs = await _repo.GetByEntityAsync(entityType, entityId, ct);
        return logs.Select(Map).ToList();
    }

    public async Task<List<AuditLogDto>> GetByUserAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var logs = await _repo.GetByUserAsync(userId, from, to, ct);
        return logs.Select(Map).ToList();
    }

    private static AuditLogDto Map(AuditLog l) => new()
    {
        Id = l.Id, Action = l.Action.ToString(), EntityType = l.EntityType,
        EntityId = l.EntityId, UserId = l.UserId, UserName = l.UserName,
        Timestamp = l.Timestamp, OldValues = l.OldValues, NewValues = l.NewValues,
        CorrelationId = l.CorrelationId
    };
}
