// src/Hei.Domain/Entities/HeiModelVersion.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Versión de un modelo HEI con su conjunto de dimensiones y criterios.</summary>
public class HeiModelVersion : BaseEntity
{
    /// <summary>Identificador del modelo padre.</summary>
    public Guid HeiModelId { get; set; }

    /// <summary>Navegación al modelo padre.</summary>
    public HeiModel HeiModel { get; set; } = null!;

    /// <summary>Número de versión (ej: "1.0", "2.0").</summary>
    public string VersionNumber { get; set; } = string.Empty;

    /// <summary>Estado actual de la versión.</summary>
    public ModelVersionStatus Status { get; set; } = ModelVersionStatus.Draft;

    /// <summary>Fecha de publicación (null si aún es borrador).</summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>Notas de la versión.</summary>
    public string? ReleaseNotes { get; set; }

    /// <summary>Dimensiones incluidas en esta versión.</summary>
    public ICollection<HeiDimension> Dimensions { get; set; } = new List<HeiDimension>();

    /// <summary>Evaluaciones realizadas con esta versión.</summary>
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}
