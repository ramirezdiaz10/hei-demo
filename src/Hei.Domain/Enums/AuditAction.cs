// src/Hei.Domain/Enums/AuditAction.cs
namespace Hei.Domain.Enums;

/// <summary>Acciones auditables del sistema.</summary>
public enum AuditAction
{
    Created = 0,
    Updated = 1,
    Deleted = 2,
    StatusChanged = 3,
    Published = 4,
    Closed = 5,
    EvidenceUploaded = 6,
    ScoreCalculated = 7
}
