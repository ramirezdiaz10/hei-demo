// src/Hei.Domain/Enums/AssessmentStatus.cs
namespace Hei.Domain.Enums;

/// <summary>Estado del ciclo de vida de una evaluación.</summary>
public enum AssessmentStatus
{
    /// <summary>Evaluación en borrador, aún no iniciada.</summary>
    Draft = 0,

    /// <summary>Evaluación en progreso.</summary>
    InProgress = 1,

    /// <summary>En revisión por un revisor diferente al evaluador.</summary>
    UnderReview = 2,

    /// <summary>Evaluación cerrada y congelada.</summary>
    Closed = 3,

    /// <summary>Evaluación cancelada.</summary>
    Cancelled = 4
}
