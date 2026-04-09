// src/Hei.Infrastructure/Identity/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace Hei.Infrastructure.Identity;

/// <summary>Usuario de la aplicación extendiendo IdentityUser.</summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>Nombre completo del usuario.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Fecha de creación.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Indica si el usuario está activo.</summary>
    public bool IsActive { get; set; } = true;
}
