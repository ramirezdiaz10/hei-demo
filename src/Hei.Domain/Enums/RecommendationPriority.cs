// src/Hei.Domain/Enums/RecommendationPriority.cs
namespace Hei.Domain.Enums;

/// <summary>Prioridad de una recomendación generada.</summary>
public enum RecommendationPriority
{
    /// <summary>Prioridad crítica: requiere atención inmediata.</summary>
    Critical = 0,

    /// <summary>Prioridad alta.</summary>
    High = 1,

    /// <summary>Prioridad media.</summary>
    Medium = 2,

    /// <summary>Prioridad baja.</summary>
    Low = 3
}
