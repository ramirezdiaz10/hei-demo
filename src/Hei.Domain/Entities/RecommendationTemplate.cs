// src/Hei.Domain/Entities/RecommendationTemplate.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Template predefinido para generar recomendaciones automáticas.</summary>
public class RecommendationTemplate : BaseEntity
{
    /// <summary>Identificador del criterio asociado (opcional: puede ser genérico).</summary>
    public Guid? HeiCriterionId { get; set; }

    /// <summary>Navegación al criterio.</summary>
    public HeiCriterion? HeiCriterion { get; set; }

    /// <summary>Condición: puntaje normalizado por debajo del cual se activa el template.</summary>
    public decimal ThresholdBelow { get; set; }

    /// <summary>Título del template.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Descripción del template.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Prioridad sugerida.</summary>
    public RecommendationPriority Priority { get; set; }
}
