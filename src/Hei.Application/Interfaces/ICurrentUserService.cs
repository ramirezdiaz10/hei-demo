// src/Hei.Application/Interfaces/ICurrentUserService.cs
namespace Hei.Application.Interfaces;

/// <summary>Servicio para obtener información del usuario autenticado actual.</summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    bool IsInRole(string role);
}
