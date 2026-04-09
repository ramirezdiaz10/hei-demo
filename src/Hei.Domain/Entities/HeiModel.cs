// src/Hei.Domain/Entities/HeiModel.cs
namespace Hei.Domain.Entities;

/// <summary>Modelo HEI: define la estructura de evaluación de preservación digital.</summary>
public class HeiModel : BaseEntity
{
    /// <summary>Nombre del modelo.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Descripción del propósito del modelo.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Código único del modelo (ej: "HEI-BASE").</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Versiones de este modelo.</summary>
    public ICollection<HeiModelVersion> Versions { get; set; } = new List<HeiModelVersion>();
}
