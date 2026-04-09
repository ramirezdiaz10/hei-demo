// src/Hei.Infrastructure/Data/AuditLogRepository.cs
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hei.Infrastructure.Data;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly HeiDbContext _context;

    public AuditLogRepository(HeiDbContext context)
    {
        _context = context;
    }

    public async Task<AuditLog> AddAsync(AuditLog log, CancellationToken ct = default)
    {
        await _context.AuditLogs.AddAsync(log, ct);
        await _context.SaveChangesAsync(ct);
        return log;
    }

    public async Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default)
    {
        return await _context.AuditLogs
            .Where(l => l.EntityType == entityType && l.EntityId == entityId)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByUserAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var query = _context.AuditLogs.Where(l => l.UserId == userId);
        if (from.HasValue) query = query.Where(l => l.Timestamp >= from.Value);
        if (to.HasValue) query = query.Where(l => l.Timestamp <= to.Value);
        return await query.OrderByDescending(l => l.Timestamp).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByActionAsync(AuditAction action, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var query = _context.AuditLogs.Where(l => l.Action == action);
        if (from.HasValue) query = query.Where(l => l.Timestamp >= from.Value);
        if (to.HasValue) query = query.Where(l => l.Timestamp <= to.Value);
        return await query.OrderByDescending(l => l.Timestamp).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AuditLog>> GetByCorrelationIdAsync(string correlationId, CancellationToken ct = default)
    {
        return await _context.AuditLogs
            .Where(l => l.CorrelationId == correlationId)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync(ct);
    }
}
