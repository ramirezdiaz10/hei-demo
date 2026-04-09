// src/Hei.Blazor/Services/HeiAuthStateProvider.cs
using System.Security.Claims;
using Hei.Infrastructure.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Identity;

namespace Hei.Blazor.Services;

/// <summary>
/// Proveedor de estado de autenticación para Blazor Server.
/// Persiste la sesión en ProtectedSessionStorage para sobrevivir recargas de página.
/// </summary>
public class HeiAuthStateProvider : AuthenticationStateProvider
{
    private const string StorageKey = "hei_auth_email";
    private readonly ProtectedSessionStorage _sessionStorage;
    private readonly UserManager<ApplicationUser> _userManager;
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());
    private bool _initialized;

    public HeiAuthStateProvider(ProtectedSessionStorage sessionStorage, UserManager<ApplicationUser> userManager)
    {
        _sessionStorage = sessionStorage;
        _userManager = userManager;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_initialized)
        {
            try
            {
                var result = await _sessionStorage.GetAsync<string>(StorageKey);
                _initialized = true;
                if (result.Success && !string.IsNullOrEmpty(result.Value))
                {
                    var user = await _userManager.FindByEmailAsync(result.Value);
                    if (user != null)
                        _currentUser = await BuildPrincipalAsync(user);
                }
            }
            catch (InvalidOperationException)
            {
                // JS interop no disponible durante prerendering; se reintenta cuando el circuito conecta
            }
        }
        return new AuthenticationState(_currentUser);
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;

        var valid = await _userManager.CheckPasswordAsync(user, password);
        if (!valid) return false;

        _currentUser = await BuildPrincipalAsync(user);
        await _sessionStorage.SetAsync(StorageKey, email);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        return true;
    }

    public async Task LogoutAsync()
    {
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        try { await _sessionStorage.DeleteAsync(StorageKey); }
        catch (InvalidOperationException) { }
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public string? GetUserId() => _currentUser.FindFirstValue(ClaimTypes.NameIdentifier);
    public string? GetUserName() => _currentUser.FindFirstValue(ClaimTypes.Name);

    private async Task<ClaimsPrincipal> BuildPrincipalAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "HeiAuth"));
    }
}
