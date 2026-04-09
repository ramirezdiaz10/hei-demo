// src/Hei.Domain/Enums/ResponseScale.cs
namespace Hei.Domain.Enums;

/// <summary>Escala de respuesta permitida para un criterio.</summary>
public enum ResponseScale
{
    /// <summary>Binaria: 0 = No cumple, 1 = Cumple.</summary>
    Binary = 0,

    /// <summary>Ternaria: 0 = No cumple, 0.5 = Parcial, 1 = Cumple.</summary>
    Ternary = 1,

    /// <summary>Cinco niveles: 0 a 5.</summary>
    FiveLevel = 2,

    /// <summary>Porcentaje: 0 a 100.</summary>
    Percentage = 3
}
