// src/Hei.Domain/Entities/AssessmentResponse.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Respuesta de un evaluador a un criterio específico en una evaluación.</summary>
public class AssessmentResponse : BaseEntity
{
    /// <summary>Identificador de la evaluación.</summary>
    public Guid AssessmentId { get; set; }

    /// <summary>Navegación a la evaluación.</summary>
    public Assessment Assessment { get; set; } = null!;

    /// <summary>Identificador del criterio.</summary>
    public Guid HeiCriterionId { get; set; }

    /// <summary>Navegación al criterio.</summary>
    public HeiCriterion HeiCriterion { get; set; } = null!;

    /// <summary>Valor crudo de la respuesta.</summary>
    public decimal RawValue { get; set; }

    /// <summary>Valor normalizado (0-100).</summary>
    public decimal NormalizedValue { get; set; }

    /// <summary>Justificación del evaluador.</summary>
    public string? Justification { get; set; }

    /// <summary>Observaciones adicionales.</summary>
    public string? Notes { get; set; }

    /// <summary>Fecha en que se respondió.</summary>
    public DateTime RespondedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Evidencias adjuntas a esta respuesta.</summary>
    public ICollection<EvidenceItem> EvidenceItems { get; set; } = new List<EvidenceItem>();
}
