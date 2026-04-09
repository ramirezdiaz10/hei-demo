// src/Hei.Domain/Entities/HeiCriterion.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Criterio de evaluación dentro de una dimensión.</summary>
public class HeiCriterion : BaseEntity
{
    /// <summary>Identificador de la dimensión.</summary>
    public Guid HeiDimensionId { get; set; }

    /// <summary>Navegación a la dimensión.</summary>
    public HeiDimension HeiDimension { get; set; } = null!;

    /// <summary>Código del criterio (ej: "C1.1").</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Nombre del criterio.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Descripción detallada del criterio.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Importancia del criterio (Gate, Critical, Desirable).</summary>
    public CriterionImportance Importance { get; set; }

    /// <summary>Método de evaluación.</summary>
    public EvaluationMethod EvaluationMethod { get; set; }

    /// <summary>Escala de respuesta.</summary>
    public ResponseScale ResponseScale { get; set; }

    /// <summary>Peso del criterio dentro de su dimensión (0-100).</summary>
    public decimal Weight { get; set; }

    /// <summary>Orden de presentación dentro de la dimensión.</summary>
    public int SortOrder { get; set; }

    /// <summary>Indica si requiere evidencia obligatoria.</summary>
    public bool RequiresEvidence { get; set; }

    /// <summary>Factor de impacto para cálculo de riesgo (0-1).</summary>
    public decimal ImpactFactor { get; set; } = 0.5m;

    /// <summary>Factor de probabilidad para cálculo de riesgo (0-1).</summary>
    public decimal ProbabilityFactor { get; set; } = 0.5m;

    /// <summary>Requisitos de evidencia para este criterio.</summary>
    public ICollection<HeiEvidenceRequirement> EvidenceRequirements { get; set; } = new List<HeiEvidenceRequirement>();

    /// <summary>Respuestas de evaluaciones contra este criterio.</summary>
    public ICollection<AssessmentResponse> Responses { get; set; } = new List<AssessmentResponse>();
}
