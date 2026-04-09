// tests/Hei.Domain.Tests/ScoringEngineTests.cs
using FluentAssertions;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Services;
using Hei.Domain.ValueObjects;
using Xunit;

namespace Hei.Domain.Tests;

public class ScoringEngineTests
{
    // ---- Normalización ----

    [Theory]
    [InlineData(0, ResponseScale.Binary, 0)]
    [InlineData(1, ResponseScale.Binary, 100)]
    public void Normalize_Binary_ReturnsCorrectValue(decimal raw, ResponseScale scale, decimal expected)
    {
        ScoringEngine.NormalizeScore(raw, scale).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, ResponseScale.Ternary, 0)]
    [InlineData(0.5, ResponseScale.Ternary, 50)]
    [InlineData(1, ResponseScale.Ternary, 100)]
    public void Normalize_Ternary_ReturnsCorrectValue(decimal raw, ResponseScale scale, decimal expected)
    {
        ScoringEngine.NormalizeScore(raw, scale).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, ResponseScale.FiveLevel, 0)]
    [InlineData(3, ResponseScale.FiveLevel, 60)]
    [InlineData(5, ResponseScale.FiveLevel, 100)]
    public void Normalize_FiveLevel_ReturnsCorrectValue(decimal raw, ResponseScale scale, decimal expected)
    {
        ScoringEngine.NormalizeScore(raw, scale).Should().Be(expected);
    }

    [Fact]
    public void Normalize_Percentage_ReturnsSameValue()
    {
        ScoringEngine.NormalizeScore(75m, ResponseScale.Percentage).Should().Be(75m);
    }

    // ---- Score value object ----

    [Fact]
    public void Score_Create_Binary_Validates()
    {
        var score = Score.Create(1m, ResponseScale.Binary);
        score.NormalizedValue.Should().Be(100m);
    }

    [Fact]
    public void Score_Create_InvalidBinary_Throws()
    {
        var act = () => Score.Create(2m, ResponseScale.Binary);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---- Score por criterio ----

    [Fact]
    public void CalculateCriterionScore_ReturnsWeightedValue()
    {
        ScoringEngine.CalculateCriterionScore(80m, 25m).Should().Be(2000m);
    }

    // ---- Score por dimensión ----

    [Fact]
    public void CalculateDimensionScore_WeightedAverage()
    {
        var data = new List<(decimal, decimal)>
        {
            (100m, 30m),  // peso 30
            (50m, 20m),   // peso 20
            (0m, 10m)     // peso 10
        };
        // (100*30 + 50*20 + 0*10) / (30+20+10) = (3000+1000+0)/60 = 66.666...
        var result = ScoringEngine.CalculateDimensionScore(data);
        result.Should().BeApproximately(66.67m, 0.01m);
    }

    [Fact]
    public void CalculateDimensionScore_EmptyList_ReturnsZero()
    {
        ScoringEngine.CalculateDimensionScore(new List<(decimal, decimal)>()).Should().Be(0m);
    }

    // ---- Score global ----

    [Fact]
    public void CalculateGlobalScore_WeightedAverage()
    {
        var data = new List<(decimal, decimal)>
        {
            (90m, 20m),
            (70m, 30m),
            (50m, 50m)
        };
        // (90*20 + 70*30 + 50*50) / (20+30+50) = (1800+2100+2500)/100 = 64
        ScoringEngine.CalculateGlobalScore(data).Should().Be(64m);
    }

    // ---- Gates ----

    [Fact]
    public void GetFailedGates_FailingGate_ReturnsCode()
    {
        var criterion = new HeiCriterion { Code = "C1.1", Importance = CriterionImportance.Gate };
        var data = new List<(HeiCriterion, decimal)> { (criterion, 50m) };
        var failed = ScoringEngine.GetFailedGates(data);
        failed.Should().ContainSingle().Which.Should().Be("C1.1");
    }

    [Fact]
    public void GetFailedGates_PassingGate_ReturnsEmpty()
    {
        var criterion = new HeiCriterion { Code = "C1.1", Importance = CriterionImportance.Gate };
        var data = new List<(HeiCriterion, decimal)> { (criterion, 100m) };
        ScoringEngine.GetFailedGates(data).Should().BeEmpty();
    }

    [Fact]
    public void GetFailedGates_IgnoresNonGate()
    {
        var criterion = new HeiCriterion { Code = "C1.2", Importance = CriterionImportance.Critical };
        var data = new List<(HeiCriterion, decimal)> { (criterion, 0m) };
        ScoringEngine.GetFailedGates(data).Should().BeEmpty();
    }

    // ---- Clasificación ----

    [Theory]
    [InlineData(90, 0, SuitabilityClassification.Suitable)]
    [InlineData(85, 0, SuitabilityClassification.Suitable)]
    [InlineData(80, 0, SuitabilityClassification.Conditional)]
    [InlineData(70, 0, SuitabilityClassification.Conditional)]
    [InlineData(60, 0, SuitabilityClassification.NotSuitable)]
    [InlineData(95, 1, SuitabilityClassification.Conditional)]
    [InlineData(95, 2, SuitabilityClassification.NotSuitable)]
    [InlineData(50, 3, SuitabilityClassification.NotSuitable)]
    public void Classify_ReturnsCorrectClassification(decimal score, int gatesFailed, SuitabilityClassification expected)
    {
        ScoringEngine.Classify(score, gatesFailed).Should().Be(expected);
    }

    // ---- Riesgo ----

    [Fact]
    public void CalculateRiskIndex_FullScore_ReturnsZero()
    {
        var data = new List<(decimal, decimal, decimal)> { (100m, 0.8m, 0.7m) };
        ScoringEngine.CalculateRiskIndex(data).Should().Be(0m);
    }

    [Fact]
    public void CalculateRiskIndex_ZeroScore_ReturnsHundred()
    {
        var data = new List<(decimal, decimal, decimal)> { (0m, 0.8m, 0.7m) };
        ScoringEngine.CalculateRiskIndex(data).Should().Be(100m);
    }

    [Fact]
    public void CalculateRiskIndex_MixedScores_CalculatesCorrectly()
    {
        var data = new List<(decimal, decimal, decimal)>
        {
            (100m, 0.5m, 0.5m),  // gap=0, risk=0
            (0m, 0.5m, 0.5m),    // gap=1, risk=0.25, max=0.25
        };
        // sumRisk = 0 + 0.25 = 0.25, sumMax = 0.25 + 0.25 = 0.50, index = 50
        ScoringEngine.CalculateRiskIndex(data).Should().Be(50m);
    }

    [Theory]
    [InlineData(0, RiskLevel.Low)]
    [InlineData(24.99, RiskLevel.Low)]
    [InlineData(25, RiskLevel.Medium)]
    [InlineData(49.99, RiskLevel.Medium)]
    [InlineData(50, RiskLevel.High)]
    [InlineData(74.99, RiskLevel.High)]
    [InlineData(75, RiskLevel.Critical)]
    [InlineData(100, RiskLevel.Critical)]
    public void ClassifyRisk_ReturnsCorrectLevel(decimal index, RiskLevel expected)
    {
        ScoringEngine.ClassifyRisk(index).Should().Be(expected);
    }
}
