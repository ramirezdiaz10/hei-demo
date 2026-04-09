// src/Hei.Domain/Entities/AssessmentScore.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Puntaje calculado de una evaluación completa.</summary>
public class AssessmentScore : BaseEntity
{
    /// <summary>Identificador de la evaluación.</summary>
    public Guid AssessmentId { get; set; }

    /// <summary>Navegación a la evaluación.</summary>
    public Assessment Assessment { get; set; } = null!;

    /// <summary>Puntaje global (0-100).</summary>
    public decimal GlobalScore { get; set; }

    /// <summary>Clasificación de aptitud.</summary>
    public SuitabilityClassification Classification { get; set; }

    /// <summary>Cantidad de gates fallidos.</summary>
    public int GatesFailedCount { get; set; }

    /// <summary>Lista serializada de códigos de gates fallidos.</summary>
    public string FailedGatesCodes { get; set; } = string.Empty;

    /// <summary>Índice de riesgo calculado (0-100).</summary>
    public decimal RiskIndex { get; set; }

    /// <summary>Nivel de riesgo.</summary>
    public RiskLevel RiskLevel { get; set; }

    /// <summary>Fecha del cálculo.</summary>
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Puntajes por dimensión.</summary>
    public ICollection<AssessmentDimensionScore> DimensionScores { get; set; } = new List<AssessmentDimensionScore>();
}
