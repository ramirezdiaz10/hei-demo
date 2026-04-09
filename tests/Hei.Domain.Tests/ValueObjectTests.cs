// tests/Hei.Domain.Tests/ValueObjectTests.cs
using FluentAssertions;
using Hei.Domain.Enums;
using Hei.Domain.ValueObjects;
using Xunit;

namespace Hei.Domain.Tests;

public class ValueObjectTests
{
    [Fact]
    public void Weight_Create_ValidRange_Succeeds()
    {
        var w = Weight.Create(50m);
        w.Value.Should().Be(50m);
    }

    [Fact]
    public void Weight_Create_NegativeValue_Throws()
    {
        var act = () => Weight.Create(-1m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Weight_Create_Over100_Throws()
    {
        var act = () => Weight.Create(101m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Weight_ImplicitConversion_ReturnsDecimal()
    {
        decimal val = Weight.Create(75m);
        val.Should().Be(75m);
    }

    [Fact]
    public void HashValue_ComputeFromBytes_ReturnsSHA256()
    {
        var data = System.Text.Encoding.UTF8.GetBytes("hola mundo");
        var hash = HashValue.ComputeFromBytes(data);
        hash.Algorithm.Should().Be("SHA-256");
        hash.Value.Should().NotBeEmpty();
        hash.Value.Length.Should().Be(64); // SHA-256 = 32 bytes = 64 hex chars
    }

    [Fact]
    public void HashValue_FromHex_StoresUpperCase()
    {
        var hash = HashValue.FromHex("abcdef0123456789");
        hash.Value.Should().Be("ABCDEF0123456789");
    }

    [Fact]
    public void HashValue_Equality_Works()
    {
        var h1 = HashValue.FromHex("ABC123");
        var h2 = HashValue.FromHex("abc123");
        h1.Should().Be(h2);
    }

    [Fact]
    public void Score_Create_FiveLevel_NormalizesCorrectly()
    {
        var score = Score.Create(3m, ResponseScale.FiveLevel);
        score.RawValue.Should().Be(3m);
        score.NormalizedValue.Should().Be(60m);
    }

    [Fact]
    public void Score_Create_Percentage_PassesThrough()
    {
        var score = Score.Create(82m, ResponseScale.Percentage);
        score.NormalizedValue.Should().Be(82m);
    }

    [Fact]
    public void Score_Create_InvalidFiveLevel_Throws()
    {
        var act = () => Score.Create(6m, ResponseScale.FiveLevel);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
