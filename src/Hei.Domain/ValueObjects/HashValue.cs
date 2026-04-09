// src/Hei.Domain/ValueObjects/HashValue.cs
using System.Security.Cryptography;
using System.Text;

namespace Hei.Domain.ValueObjects;

/// <summary>Valor objeto que representa un hash SHA-256 de un archivo o contenido.</summary>
public sealed class HashValue : IEquatable<HashValue>
{
    /// <summary>Algoritmo utilizado (siempre SHA-256).</summary>
    public string Algorithm { get; }

    /// <summary>Valor hexadecimal del hash.</summary>
    public string Value { get; }

    private HashValue(string algorithm, string value)
    {
        Algorithm = algorithm;
        Value = value;
    }

    /// <summary>Crea un HashValue a partir de un valor hexadecimal ya calculado.</summary>
    public static HashValue FromHex(string hexValue)
    {
        if (string.IsNullOrWhiteSpace(hexValue))
            throw new ArgumentException("El valor del hash no puede estar vacío.", nameof(hexValue));
        return new HashValue("SHA-256", hexValue.ToUpperInvariant());
    }

    /// <summary>Calcula el hash SHA-256 de un stream.</summary>
    public static HashValue ComputeFromStream(Stream stream)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(stream);
        var hex = Convert.ToHexString(hashBytes);
        return new HashValue("SHA-256", hex);
    }

    /// <summary>Calcula el hash SHA-256 de un arreglo de bytes.</summary>
    public static HashValue ComputeFromBytes(byte[] data)
    {
        var hashBytes = SHA256.HashData(data);
        var hex = Convert.ToHexString(hashBytes);
        return new HashValue("SHA-256", hex);
    }

    public bool Equals(HashValue? other)
    {
        if (other is null) return false;
        return Algorithm == other.Algorithm && Value == other.Value;
    }

    public override bool Equals(object? obj) => Equals(obj as HashValue);
    public override int GetHashCode() => HashCode.Combine(Algorithm, Value);
    public override string ToString() => $"{Algorithm}:{Value}";
}
