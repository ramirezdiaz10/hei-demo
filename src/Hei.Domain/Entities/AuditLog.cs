// src/Hei.Domain/Entities/AuditLog.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Registro de auditoría de acciones del sistema.</summary>
public class AuditLog
{
    /// <summary>Identificador del registro.</summary>
    public Guid Id { get; set; }

    /// <summary>Acción realizada.</summary>
    public AuditAction Action { get; set; }

    /// <summary>Tipo de entidad afectada.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Identificador de la entidad afectada.</summary>
    public string EntityId { get; set; } = string.Empty;

    /// <summary>ID del usuario que realizó la acción.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Nombre del usuario.</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>Fecha y hora de la acción.</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>Valores anteriores (JSON serializado).</summary>
    public string? OldValues { get; set; }

    /// <summary>Valores nuevos (JSON serializado).</summary>
    public string? NewValues { get; set; }

    /// <summary>ID de correlación para trazabilidad.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>Dirección IP del cliente.</summary>
    public string? IpAddress { get; set; }
}
