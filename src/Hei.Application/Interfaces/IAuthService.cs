// src/Hei.Application/Interfaces/IAuthService.cs
using Hei.Application.DTOs.Auth;

namespace Hei.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<LoginResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
