// src/Hei.Domain/Entities/Assessment.cs
using Hei.Domain.Enums;

namespace Hei.Domain.Entities;

/// <summary>Evaluación de una solución contra una versión del modelo HEI.</summary>
public class Assessment : BaseEntity
{
    /// <summary>Identificador de la solución evaluada.</summary>
    public Guid SolutionId { get; set; }

    /// <summary>Navegación a la solución.</summary>
    public Solution Solution { get; set; } = null!;

    /// <summary>Identificador de la versión del modelo HEI usada.</summary>
    public Guid HeiModelVersionId { get; set; }

    /// <summary>Navegación a la versión del modelo.</summary>
    public HeiModelVersion HeiModelVersion { get; set; } = null!;

    /// <summary>Título de la evaluación.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Estado actual de la evaluación.</summary>
    public AssessmentStatus Status { get; set; } = AssessmentStatus.Draft;

    /// <summary>ID del evaluador.</summary>
    public string EvaluatorId { get; set; } = string.Empty;

    /// <summary>ID del revisor (debe ser distinto al evaluador).</summary>
    public string? ReviewerId { get; set; }

    /// <summary>Fecha de inicio de la evaluación.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Fecha de cierre de la evaluación.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Snapshot JSON congelado al cierre.</summary>
    public string? ClosedSnapshot { get; set; }

    /// <summary>Respuestas de criterios.</summary>
    public ICollection<AssessmentResponse> Responses { get; set; } = new List<AssessmentResponse>();

    /// <summary>Puntaje calculado de la evaluación.</summary>
    public AssessmentScore? Score { get; set; }

    /// <summary>Recomendaciones generadas.</summary>
    public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}
