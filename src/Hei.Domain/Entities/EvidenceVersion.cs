// src/Hei.Domain/Entities/EvidenceVersion.cs
namespace Hei.Domain.Entities;

/// <summary>Versión histórica de un archivo de evidencia.</summary>
public class EvidenceVersion : BaseEntity
{
    /// <summary>Identificador del elemento de evidencia.</summary>
    public Guid EvidenceItemId { get; set; }

    /// <summary>Navegación al elemento de evidencia.</summary>
    public EvidenceItem EvidenceItem { get; set; } = null!;

    /// <summary>Número de versión.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Ruta de almacenamiento de esta versión.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Hash SHA-256 de esta versión.</summary>
    public string HashValue { get; set; } = string.Empty;

    /// <summary>Tamaño en bytes.</summary>
    public long FileSizeBytes { get; set; }

    /// <summary>Motivo del cambio de versión.</summary>
    public string? ChangeReason { get; set; }
}
