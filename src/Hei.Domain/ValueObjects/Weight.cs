// src/Hei.Domain/ValueObjects/Weight.cs
namespace Hei.Domain.ValueObjects;

/// <summary>Valor objeto que representa un peso/ponderación (0-100).</summary>
public sealed class Weight : IEquatable<Weight>
{
    /// <summary>Valor del peso entre 0 y 100.</summary>
    public decimal Value { get; }

    private Weight(decimal value)
    {
        Value = value;
    }

    /// <summary>Crea un peso validando que esté en el rango permitido.</summary>
    public static Weight Create(decimal value)
    {
        if (value < 0m || value > 100m)
            throw new ArgumentOutOfRangeException(nameof(value),
                "El peso debe estar entre 0 y 100.");
        return new Weight(value);
    }

    public bool Equals(Weight? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as Weight);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => $"{Value:F2}";

    public static implicit operator decimal(Weight w) => w.Value;
}
