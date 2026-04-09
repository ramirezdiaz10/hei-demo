// src/Hei.Domain/Enums/CriterionImportance.cs
namespace Hei.Domain.Enums;

/// <summary>Nivel de importancia de un criterio dentro de la evaluación.</summary>
public enum CriterionImportance
{
    /// <summary>Criterio obligatorio que actúa como compuerta: si no se cumple, la solución no puede ser Suitable.</summary>
    Gate = 0,

    /// <summary>Criterio crítico con alto peso en la calificación.</summary>
    Critical = 1,

    /// <summary>Criterio deseable pero no determinante.</summary>
    Desirable = 2
}
