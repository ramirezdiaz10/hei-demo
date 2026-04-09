// src/Hei.Domain/Entities/Solution.cs
namespace Hei.Domain.Entities;

/// <summary>Solución tecnológica a evaluar para preservación digital.</summary>
public class Solution : BaseEntity
{
    /// <summary>Nombre de la solución.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Proveedor o fabricante.</summary>
    public string Vendor { get; set; } = string.Empty;

    /// <summary>Versión de la solución.</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>Descripción general de la solución.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>URL del sitio web del producto.</summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>Tipo de licencia.</summary>
    public string? LicenseType { get; set; }

    /// <summary>Evaluaciones realizadas a esta solución.</summary>
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}
