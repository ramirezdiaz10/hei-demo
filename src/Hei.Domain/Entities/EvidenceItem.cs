// src/Hei.Domain/Entities/EvidenceItem.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Elemento de evidencia adjuntado a una respuesta de evaluación.</summary>
public class EvidenceItem : BaseEntity
{
    /// <summary>Identificador de la respuesta.</summary>
    public Guid AssessmentResponseId { get; set; }

    /// <summary>Navegación a la respuesta.</summary>
    public AssessmentResponse AssessmentResponse { get; set; } = null!;

    /// <summary>Nombre original del archivo.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Ruta de almacenamiento en el sistema.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Tipo MIME del archivo.</summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>Tamaño en bytes.</summary>
    public long FileSizeBytes { get; set; }

    /// <summary>Tipo de evidencia.</summary>
    public EvidenceType EvidenceType { get; set; }

    /// <summary>Hash SHA-256 del archivo.</summary>
    public string HashAlgorithm { get; set; } = "SHA-256";

    /// <summary>Valor hexadecimal del hash.</summary>
    public string HashValue { get; set; } = string.Empty;

    /// <summary>Descripción proporcionada por el evaluador.</summary>
    public string? Description { get; set; }

    /// <summary>Versiones de este archivo de evidencia.</summary>
    public ICollection<EvidenceVersion> Versions { get; set; } = new List<EvidenceVersion>();
}
