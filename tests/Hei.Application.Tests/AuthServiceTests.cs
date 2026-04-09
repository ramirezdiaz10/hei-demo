// tests/Hei.Application.Tests/AuthServiceTests.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using Hei.Application.DTOs.Auth;
using Hei.Infrastructure.Identity;
using Hei.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;

namespace Hei.Application.Tests;

public class AuthServiceTests
{
    private const string JwtKey = "HEI-TestKey-2024-MinLength32Characters!!";
    private const string JwtIssuer = "HEI-Test";
    private const string JwtAudience = "HEI-Test";

    private readonly Mock<UserManager<ApplicationUser>> _userManager;
    private readonly Mock<SignInManager<ApplicationUser>> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthServiceTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManager = new Mock<UserManager<ApplicationUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        var contextAccessor = new Mock<IHttpContextAccessor>();
        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();
        _signInManager = new Mock<SignInManager<ApplicationUser>>(
            _userManager.Object, contextAccessor.Object, claimsFactory.Object, null!, null!, null!, null!);

        var configData = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = JwtKey,
            ["Jwt:Issuer"] = JwtIssuer,
            ["Jwt:Audience"] = JwtAudience,
            ["Jwt:ExpirationHours"] = "8"
        };
        _configuration = new ConfigurationBuilder().AddInMemoryCollection(configData).Build();
    }

    private AuthService CreateService() => new(_userManager.Object, _signInManager.Object, _configuration);

    [Fact]
    public async Task Login_ValidCredentials_ReturnsJwtToken()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", UserName = "admin@hei.local", FullName = "Admin" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "Admin123!", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

        var result = await CreateService().LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "Admin123!" });

        result.Token.Should().NotBeNullOrEmpty();
        result.Email.Should().Be("admin@hei.local");
        result.FullName.Should().Be("Admin");
        result.Roles.Should().Contain("Admin");
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_ValidCredentials_TokenIsValidJwt()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", UserName = "admin@hei.local", FullName = "Admin" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "Admin123!", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });

        var result = await CreateService().LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "Admin123!" });

        // Validate the JWT can be parsed and verified
        var handler = new JwtSecurityTokenHandler();
        var validationParams = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = JwtIssuer,
            ValidAudience = JwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey))
        };

        var principal = handler.ValidateToken(result.Token, validationParams, out var validatedToken);
        principal.Should().NotBeNull();
        validatedToken.Should().BeOfType<JwtSecurityToken>();
    }

    [Fact]
    public async Task Login_ValidCredentials_TokenContainsCorrectClaims()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", UserName = "admin@hei.local", FullName = "Admin User" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "Admin123!", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin", "Evaluator" });

        var result = await CreateService().LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "Admin123!" });

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(result.Token);

        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "u1");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Email && c.Value == "admin@hei.local");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Name && c.Value == "Admin User");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Admin");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Evaluator");
        jwt.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Jti);
    }

    [Fact]
    public async Task Login_InvalidEmail_ThrowsUnauthorized()
    {
        _userManager.Setup(m => m.FindByEmailAsync("noexiste@hei.local")).ReturnsAsync((ApplicationUser?)null);

        var service = CreateService();
        var act = () => service.LoginAsync(new LoginRequest { Email = "noexiste@hei.local", Password = "pass" });

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*inválidas*");
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorized()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", FullName = "Admin" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "wrongpass", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

        var service = CreateService();
        var act = () => service.LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "wrongpass" });

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*inválidas*");
    }

    [Fact]
    public async Task Login_TokenExpiration_Is8Hours()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", FullName = "Admin" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "Admin123!", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string>());

        var before = DateTime.UtcNow;
        var result = await CreateService().LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "Admin123!" });

        result.ExpiresAt.Should().BeCloseTo(before.AddHours(8), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Login_TokenWithWrongKey_FailsValidation()
    {
        var user = new ApplicationUser { Id = "u1", Email = "admin@hei.local", FullName = "Admin" };
        _userManager.Setup(m => m.FindByEmailAsync("admin@hei.local")).ReturnsAsync(user);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(user, "Admin123!", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManager.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string>());

        var result = await CreateService().LoginAsync(new LoginRequest { Email = "admin@hei.local", Password = "Admin123!" });

        var handler = new JwtSecurityTokenHandler();
        var badParams = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("WRONG-KEY-That-Is-Definitely-Not-Right!!")),
            ValidateIssuer = false,
            ValidateAudience = false
        };

        var act = () => handler.ValidateToken(result.Token, badParams, out _);
        act.Should().Throw<SecurityTokenSignatureKeyNotFoundException>();
    }
}
