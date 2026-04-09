// src/Hei.Domain/Entities/AssessmentDimensionScore.cs
namespace Hei.Domain.Entities;

/// <summary>Puntaje calculado por dimensión dentro de una evaluación.</summary>
public class AssessmentDimensionScore : BaseEntity
{
    /// <summary>Identificador del puntaje de evaluación.</summary>
    public Guid AssessmentScoreId { get; set; }

    /// <summary>Navegación al puntaje de evaluación.</summary>
    public AssessmentScore AssessmentScore { get; set; } = null!;

    /// <summary>Identificador de la dimensión.</summary>
    public Guid HeiDimensionId { get; set; }

    /// <summary>Navegación a la dimensión.</summary>
    public HeiDimension HeiDimension { get; set; } = null!;

    /// <summary>Puntaje de la dimensión (0-100).</summary>
    public decimal DimensionScore { get; set; }

    /// <summary>Peso de la dimensión usado en el cálculo.</summary>
    public decimal WeightUsed { get; set; }

    /// <summary>Cantidad de criterios evaluados en esta dimensión.</summary>
    public int CriteriaEvaluatedCount { get; set; }

    /// <summary>Cantidad total de criterios en esta dimensión.</summary>
    public int CriteriaTotalCount { get; set; }
}
