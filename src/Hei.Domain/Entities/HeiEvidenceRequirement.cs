// src/Hei.Domain/Entities/HeiEvidenceRequirement.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Requisito de evidencia asociado a un criterio.</summary>
public class HeiEvidenceRequirement : BaseEntity
{
    /// <summary>Identificador del criterio.</summary>
    public Guid HeiCriterionId { get; set; }

    /// <summary>Navegación al criterio.</summary>
    public HeiCriterion HeiCriterion { get; set; } = null!;

    /// <summary>Descripción de la evidencia requerida.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Tipo de evidencia esperado.</summary>
    public EvidenceType ExpectedType { get; set; }

    /// <summary>Indica si este requisito es obligatorio.</summary>
    public bool IsMandatory { get; set; }
}
