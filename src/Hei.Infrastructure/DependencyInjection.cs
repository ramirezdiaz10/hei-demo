// src/Hei.Infrastructure/DependencyInjection.cs
using System.Text;
using Hei.Application.Interfaces;
using Hei.Application.Services;
using Hei.Domain.Interfaces;
using Hei.Infrastructure.Data;
using Hei.Infrastructure.Identity;
using Hei.Infrastructure.Services;
using Hei.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Hei.Infrastructure;

/// <summary>Extensiones de registro de dependencias de infraestructura.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddHeiInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Base de datos — leer con fallback explícito para garantizar que la env var
        // ConnectionStrings__DefaultConnection sea siempre la fuente en producción
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? configuration["ConnectionStrings__DefaultConnection"]
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection no está configurada. " +
                "Establece la variable de entorno ConnectionStrings__DefaultConnection.");

        services.AddDbContext<HeiDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<HeiDbContext>()
        .AddDefaultTokenProviders();

        // JWT
        var jwtKey = configuration["Jwt:Key"] ?? "HEI-Default-Secret-Key-2024-Min32Chars!!";
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"] ?? "HEI",
                ValidAudience = configuration["Jwt:Audience"] ?? "HEI",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
        });

        // Repositorios
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Servicios de infraestructura
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Servicios de aplicación
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<ISolutionService, SolutionService>();
        services.AddScoped<IAssessmentService, AssessmentService>();
        services.AddScoped<IEvidenceService, EvidenceService>();
        services.AddScoped<IScoringService, ScoringService>();
        services.AddScoped<IRecommendationService, RecommendationService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddHttpContextAccessor();

        return services;
    }
}
