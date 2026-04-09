// src/Hei.Domain/Services/ScoringEngine.cs
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.ValueObjects;

namespace Hei.Domain.Services;

/// <summary>Motor de cálculo de puntajes, gates, clasificación y riesgo.</summary>
public static class ScoringEngine
{
    /// <summary>Normaliza un valor crudo según la escala indicada.</summary>
    public static decimal NormalizeScore(decimal rawValue, ResponseScale scale)
    {
        return Score.Normalize(rawValue, scale);
    }

    /// <summary>Calcula el puntaje ponderado de un criterio individual.</summary>
    public static decimal CalculateCriterionScore(decimal normalizedScore, decimal criterionWeight)
    {
        return normalizedScore * criterionWeight;
    }

    /// <summary>Calcula el puntaje de una dimensión como promedio ponderado de sus criterios.</summary>
    public static decimal CalculateDimensionScore(IEnumerable<(decimal NormalizedScore, decimal Weight)> criterionScores)
    {
        var items = criterionScores.ToList();
        if (items.Count == 0) return 0m;

        var sumWeighted = items.Sum(c => c.NormalizedScore * c.Weight);
        var sumWeights = items.Sum(c => c.Weight);

        return sumWeights == 0m ? 0m : sumWeighted / sumWeights;
    }

    /// <summary>Calcula el puntaje global como promedio ponderado de dimensiones.</summary>
    public static decimal CalculateGlobalScore(IEnumerable<(decimal DimensionScore, decimal DimensionWeight)> dimensionScores)
    {
        var items = dimensionScores.ToList();
        if (items.Count == 0) return 0m;

        var sumWeighted = items.Sum(d => d.DimensionScore * d.DimensionWeight);
        var sumWeights = items.Sum(d => d.DimensionWeight);

        return sumWeights == 0m ? 0m : sumWeighted / sumWeights;
    }

    /// <summary>Determina los gates fallidos a partir de las respuestas y criterios tipo Gate.</summary>
    public static List<string> GetFailedGates(IEnumerable<(HeiCriterion Criterion, decimal NormalizedScore)> gateResponses)
    {
        var failed = new List<string>();
        foreach (var (criterion, normalizedScore) in gateResponses)
        {
            if (criterion.Importance != CriterionImportance.Gate) continue;

            // Un gate falla si el puntaje normalizado es menor a 100 (no cumple completamente)
            if (normalizedScore < 100m)
            {
                failed.Add(criterion.Code);
            }
        }
        return failed;
    }

    /// <summary>Clasifica la aptitud de la solución evaluada.</summary>
    public static SuitabilityClassification Classify(decimal globalScore, int gatesFailedCount)
    {
        if (gatesFailedCount >= 2)
            return SuitabilityClassification.NotSuitable;

        if (gatesFailedCount == 1)
            return SuitabilityClassification.Conditional;

        // gates_failed_count == 0
        if (globalScore >= 85m)
            return SuitabilityClassification.Suitable;

        if (globalScore >= 70m)
            return SuitabilityClassification.Conditional;

        return SuitabilityClassification.NotSuitable;
    }

    /// <summary>Calcula el índice de riesgo basado en brecha, impacto y probabilidad.</summary>
    public static decimal CalculateRiskIndex(
        IEnumerable<(decimal NormalizedScore, decimal ImpactFactor, decimal ProbabilityFactor)> criterionData)
    {
        var items = criterionData.ToList();
        if (items.Count == 0) return 0m;

        decimal sumRisk = 0m;
        decimal sumMaxRisk = 0m;

        foreach (var (normalizedScore, impact, probability) in items)
        {
            var gap = 1m - (normalizedScore / 100m);
            var criterionRisk = gap * impact * probability;
            var maxPossibleRisk = 1m * impact * probability; // gap máximo = 1
            sumRisk += criterionRisk;
            sumMaxRisk += maxPossibleRisk;
        }

        return sumMaxRisk == 0m ? 0m : (sumRisk / sumMaxRisk) * 100m;
    }

    /// <summary>Determina el nivel de riesgo a partir del índice.</summary>
    public static RiskLevel ClassifyRisk(decimal riskIndex)
    {
        return riskIndex switch
        {
            < 25m => RiskLevel.Low,
            < 50m => RiskLevel.Medium,
            < 75m => RiskLevel.High,
            _ => RiskLevel.Critical
        };
    }
}
