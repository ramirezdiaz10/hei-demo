// src/Hei.Domain/Enums/RiskLevel.cs
namespace Hei.Domain.Enums;

/// <summary>Nivel de riesgo calculado.</summary>
public enum RiskLevel
{
    /// <summary>Riesgo bajo (0–24.99).</summary>
    Low = 0,

    /// <summary>Riesgo medio (25–49.99).</summary>
    Medium = 1,

    /// <summary>Riesgo alto (50–74.99).</summary>
    High = 2,

    /// <summary>Riesgo crítico (75–100).</summary>
    Critical = 3
}
