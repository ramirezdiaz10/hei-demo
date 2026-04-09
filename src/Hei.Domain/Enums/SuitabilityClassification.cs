// src/Hei.Domain/Enums/SuitabilityClassification.cs
namespace Hei.Domain.Enums;

/// <summary>Clasificación final de aptitud de la solución evaluada.</summary>
public enum SuitabilityClassification
{
    /// <summary>Apta para preservación digital.</summary>
    Suitable = 0,

    /// <summary>Apta con condiciones o riesgos menores.</summary>
    Conditional = 1,

    /// <summary>No apta para preservación digital.</summary>
    NotSuitable = 2
}
