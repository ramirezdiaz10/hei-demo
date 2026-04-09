// src/Hei.Domain/Enums/EvaluationMethod.cs
namespace Hei.Domain.Enums;

/// <summary>Método utilizado para evaluar un criterio.</summary>
public enum EvaluationMethod
{
    /// <summary>Evaluación manual por un evaluador humano.</summary>
    Manual = 0,

    /// <summary>Evaluación automática mediante verificación programática.</summary>
    Automatic = 1,

    /// <summary>Evaluación asistida: combina herramientas con revisión humana.</summary>
    Assisted = 2
}
