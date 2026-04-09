// src/Hei.Domain/Enums/ModelVersionStatus.cs
namespace Hei.Domain.Enums;

/// <summary>Estado del ciclo de vida de una versión del modelo HEI.</summary>
public enum ModelVersionStatus
{
    /// <summary>Borrador en edición.</summary>
    Draft = 0,

    /// <summary>Publicada y disponible para evaluaciones.</summary>
    Published = 1,

    /// <summary>Descontinuada, no se permiten nuevas evaluaciones.</summary>
    Discontinued = 2
}
