// src/Hei.Domain/Entities/HeiDimension.cs
namespace Hei.Domain.Entities;

/// <summary>Dimensión de evaluación dentro de una versión del modelo HEI.</summary>
public class HeiDimension : BaseEntity
{
    /// <summary>Identificador de la versión del modelo.</summary>
    public Guid HeiModelVersionId { get; set; }

    /// <summary>Navegación a la versión del modelo.</summary>
    public HeiModelVersion HeiModelVersion { get; set; } = null!;

    /// <summary>Nombre de la dimensión.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Descripción de la dimensión.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Código de la dimensión (ej: "D1").</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Orden de presentación.</summary>
    public int SortOrder { get; set; }

    /// <summary>Peso de la dimensión en el cálculo global (0-100).</summary>
    public decimal Weight { get; set; }

    /// <summary>Criterios de esta dimensión.</summary>
    public ICollection<HeiCriterion> Criteria { get; set; } = new List<HeiCriterion>();
}
