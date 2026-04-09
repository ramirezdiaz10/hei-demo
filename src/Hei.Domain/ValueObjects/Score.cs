// src/Hei.Domain/ValueObjects/Score.cs
using Hei.Domain.Enums;

namespace Hei.Domain.ValueObjects;

/// <summary>Valor objeto que representa un puntaje y su normalización.</summary>
public sealed class Score : IEquatable<Score>
{
    /// <summary>Valor crudo ingresado por el evaluador.</summary>
    public decimal RawValue { get; }

    /// <summary>Valor normalizado a escala 0-100.</summary>
    public decimal NormalizedValue { get; }

    /// <summary>Escala utilizada para la normalización.</summary>
    public ResponseScale Scale { get; }

    private Score(decimal rawValue, decimal normalizedValue, ResponseScale scale)
    {
        RawValue = rawValue;
        NormalizedValue = normalizedValue;
        Scale = scale;
    }

    /// <summary>Crea un Score normalizando el valor crudo según la escala indicada.</summary>
    public static Score Create(decimal rawValue, ResponseScale scale)
    {
        ValidateRawValue(rawValue, scale);
        var normalized = Normalize(rawValue, scale);
        return new Score(rawValue, normalized, scale);
    }

    /// <summary>Normaliza un valor crudo a escala 0-100 según las reglas del sistema.</summary>
    public static decimal Normalize(decimal rawValue, ResponseScale scale)
    {
        return scale switch
        {
            ResponseScale.Binary => rawValue == 1m ? 100m : 0m,
            ResponseScale.Ternary => rawValue switch
            {
                0m => 0m,
                0.5m => 50m,
                1m => 100m,
                _ => throw new ArgumentOutOfRangeException(nameof(rawValue),
                    "Valor ternario debe ser 0, 0.5 o 1.")
            },
            ResponseScale.FiveLevel => (rawValue / 5m) * 100m,
            ResponseScale.Percentage => rawValue,
            _ => throw new ArgumentOutOfRangeException(nameof(scale))
        };
    }

    private static void ValidateRawValue(decimal rawValue, ResponseScale scale)
    {
        switch (scale)
        {
            case ResponseScale.Binary:
                if (rawValue != 0m && rawValue != 1m)
                    throw new ArgumentOutOfRangeException(nameof(rawValue),
                        "Valor binario debe ser 0 o 1.");
                break;
            case ResponseScale.Ternary:
                if (rawValue != 0m && rawValue != 0.5m && rawValue != 1m)
                    throw new ArgumentOutOfRangeException(nameof(rawValue),
                        "Valor ternario debe ser 0, 0.5 o 1.");
                break;
            case ResponseScale.FiveLevel:
                if (rawValue < 0m || rawValue > 5m)
                    throw new ArgumentOutOfRangeException(nameof(rawValue),
                        "Valor de cinco niveles debe estar entre 0 y 5.");
                break;
            case ResponseScale.Percentage:
                if (rawValue < 0m || rawValue > 100m)
                    throw new ArgumentOutOfRangeException(nameof(rawValue),
                        "Porcentaje debe estar entre 0 y 100.");
                break;
        }
    }

    public bool Equals(Score? other)
    {
        if (other is null) return false;
        return RawValue == other.RawValue && Scale == other.Scale;
    }

    public override bool Equals(object? obj) => Equals(obj as Score);
    public override int GetHashCode() => HashCode.Combine(RawValue, Scale);
    public override string ToString() => $"{NormalizedValue:F2}/100 (raw: {RawValue}, scale: {Scale})";
}
