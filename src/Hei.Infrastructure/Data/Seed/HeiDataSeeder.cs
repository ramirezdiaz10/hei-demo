// src/Hei.Infrastructure/Data/Seed/HeiDataSeeder.cs
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Infrastructure.Identity;
using Hei.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hei.Infrastructure.Data.Seed;

/// <summary>Seeder de datos iniciales: roles, admin, modelo HEI base con 6 dimensiones, 24 criterios y templates.</summary>
public class HeiDataSeeder
{
    private readonly IServiceProvider _sp;

    public HeiDataSeeder(IServiceProvider sp) => _sp = sp;

    public async Task SeedAsync()
    {
        var context = _sp.GetRequiredService<HeiDbContext>();

        // Usar EnsureCreated para InMemory, Migrate para proveedores relacionales
        if (context.Database.ProviderName?.Contains("InMemory") == true)
            await context.Database.EnsureCreatedAsync();
        else
            await context.Database.MigrateAsync();

        await SeedRolesAsync();
        await SeedAdminAsync();
        await SeedHeiModelAsync(context);
    }

    private async Task SeedRolesAsync()
    {
        var roleManager = _sp.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roles = { HeiConstants.Roles.Admin, HeiConstants.Roles.Evaluator, HeiConstants.Roles.Reviewer, HeiConstants.Roles.Auditor, HeiConstants.Roles.ExecutiveReader };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private async Task SeedAdminAsync()
    {
        var userManager = _sp.GetRequiredService<UserManager<ApplicationUser>>();
        if (await userManager.FindByEmailAsync("admin@hei.local") != null) return;

        var admin = new ApplicationUser
        {
            UserName = "admin@hei.local",
            Email = "admin@hei.local",
            FullName = "Administrador HEI",
            EmailConfirmed = true,
            IsActive = true
        };
        var result = await userManager.CreateAsync(admin, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, HeiConstants.Roles.Admin);
            await userManager.AddToRoleAsync(admin, HeiConstants.Roles.Evaluator);
            await userManager.AddToRoleAsync(admin, HeiConstants.Roles.Reviewer);
        }
    }

    private async Task SeedHeiModelAsync(HeiDbContext context)
    {
        if (await context.HeiModels.AnyAsync()) return;

        var modelId = Guid.NewGuid();
        var versionId = Guid.NewGuid();
        const string admin = "system-seed";

        var model = new HeiModel
        {
            Id = modelId, Name = "Modelo HEI Base", Code = "HEI-BASE",
            Description = "Modelo base de evaluación integral para soluciones de preservación digital.",
            CreatedBy = admin
        };
        context.HeiModels.Add(model);

        var version = new HeiModelVersion
        {
            Id = versionId, HeiModelId = modelId, VersionNumber = "1.0",
            Status = ModelVersionStatus.Published, PublishedAt = DateTime.UtcNow,
            ReleaseNotes = "Versión inicial del modelo HEI con 6 dimensiones y 24 criterios.",
            CreatedBy = admin
        };
        context.HeiModelVersions.Add(version);

        // --- DIMENSIONES Y CRITERIOS ---
        var dims = BuildDimensions(versionId, admin);
        context.HeiDimensions.AddRange(dims.Select(d => d.Dimension));
        context.HeiCriteria.AddRange(dims.SelectMany(d => d.Criteria));
        context.HeiEvidenceRequirements.AddRange(dims.SelectMany(d => d.Requirements));
        context.RecommendationTemplates.AddRange(dims.SelectMany(d => d.Templates));

        await context.SaveChangesAsync();
    }

    private record DimData(HeiDimension Dimension, List<HeiCriterion> Criteria, List<HeiEvidenceRequirement> Requirements, List<RecommendationTemplate> Templates);

    private static List<DimData> BuildDimensions(Guid versionId, string createdBy)
    {
        var result = new List<DimData>();

        // D1 - Gobernanza y capacidad organizacional
        var d1Id = Guid.NewGuid();
        var d1 = new HeiDimension { Id = d1Id, HeiModelVersionId = versionId, Name = "Gobernanza y capacidad organizacional", Code = "D1", Description = "Evalúa la estructura organizativa, políticas y recursos dedicados a la preservación.", Weight = 20, SortOrder = 1, CreatedBy = createdBy };
        var d1c = new List<HeiCriterion>
        {
            Crit(d1Id, "C1.1", "Política de preservación digital", "La solución soporta la definición y gestión de políticas de preservación.", CriterionImportance.Gate, ResponseScale.Binary, 30, true, 0.9m, 0.8m, 1, createdBy),
            Crit(d1Id, "C1.2", "Roles y responsabilidades", "Permite definir roles diferenciados con permisos granulares.", CriterionImportance.Critical, ResponseScale.Ternary, 25, false, 0.7m, 0.6m, 2, createdBy),
            Crit(d1Id, "C1.3", "Planificación de la preservación", "Soporta flujos de planificación a largo plazo.", CriterionImportance.Desirable, ResponseScale.FiveLevel, 25, false, 0.5m, 0.5m, 3, createdBy),
            Crit(d1Id, "C1.4", "Sostenibilidad financiera y técnica", "Evidencia modelo de sostenibilidad a largo plazo.", CriterionImportance.Critical, ResponseScale.Ternary, 20, true, 0.8m, 0.7m, 4, createdBy),
        };

        // D2 - Ingesta y control de entrada
        var d2Id = Guid.NewGuid();
        var d2 = new HeiDimension { Id = d2Id, HeiModelVersionId = versionId, Name = "Ingesta y control de entrada", Code = "D2", Description = "Evalúa la capacidad de ingestión, validación y control de objetos digitales.", Weight = 18, SortOrder = 2, CreatedBy = createdBy };
        var d2c = new List<HeiCriterion>
        {
            Crit(d2Id, "C2.1", "Validación de formatos", "Valida formatos de archivo contra registros reconocidos (PRONOM, etc.).", CriterionImportance.Gate, ResponseScale.Binary, 30, true, 0.9m, 0.9m, 1, createdBy),
            Crit(d2Id, "C2.2", "SIP y paquetes de ingesta", "Soporta paquetes de información de envío estandarizados.", CriterionImportance.Critical, ResponseScale.Ternary, 25, true, 0.8m, 0.7m, 2, createdBy),
            Crit(d2Id, "C2.3", "Verificación de integridad en ingesta", "Calcula y verifica checksums al ingresar objetos.", CriterionImportance.Gate, ResponseScale.Binary, 25, true, 0.95m, 0.9m, 3, createdBy),
            Crit(d2Id, "C2.4", "Registro de procedencia", "Registra metadatos de procedencia del objeto ingestado.", CriterionImportance.Desirable, ResponseScale.FiveLevel, 20, false, 0.6m, 0.5m, 4, createdBy),
        };

        // D3 - Gestión del objeto digital y metadatos
        var d3Id = Guid.NewGuid();
        var d3 = new HeiDimension { Id = d3Id, HeiModelVersionId = versionId, Name = "Gestión del objeto digital y metadatos", Code = "D3", Description = "Evalúa la gestión de objetos digitales, sus representaciones y metadatos.", Weight = 18, SortOrder = 3, CreatedBy = createdBy };
        var d3c = new List<HeiCriterion>
        {
            Crit(d3Id, "C3.1", "Modelo de datos OAIS", "Implementa o se alinea con el modelo OAIS (ISO 14721).", CriterionImportance.Critical, ResponseScale.Ternary, 30, true, 0.8m, 0.7m, 1, createdBy),
            Crit(d3Id, "C3.2", "Metadatos de preservación", "Gestiona metadatos PREMIS o equivalente.", CriterionImportance.Gate, ResponseScale.Binary, 25, true, 0.9m, 0.8m, 2, createdBy),
            Crit(d3Id, "C3.3", "Versionado de objetos", "Mantiene versiones de los objetos digitales.", CriterionImportance.Critical, ResponseScale.Ternary, 25, false, 0.7m, 0.6m, 3, createdBy),
            Crit(d3Id, "C3.4", "Migración de formatos", "Soporta estrategias de migración de formatos.", CriterionImportance.Desirable, ResponseScale.FiveLevel, 20, false, 0.6m, 0.5m, 4, createdBy),
        };

        // D4 - Integridad, autenticidad y cadena de custodia
        var d4Id = Guid.NewGuid();
        var d4 = new HeiDimension { Id = d4Id, HeiModelVersionId = versionId, Name = "Integridad, autenticidad y cadena de custodia", Code = "D4", Description = "Evalúa los mecanismos de integridad, autenticidad y trazabilidad.", Weight = 18, SortOrder = 4, CreatedBy = createdBy };
        var d4c = new List<HeiCriterion>
        {
            Crit(d4Id, "C4.1", "Verificación periódica de integridad", "Ejecuta verificaciones de integridad (fixity checks) de forma periódica.", CriterionImportance.Gate, ResponseScale.Binary, 30, true, 0.95m, 0.9m, 1, createdBy),
            Crit(d4Id, "C4.2", "Cadena de custodia", "Registra toda la cadena de custodia de los objetos.", CriterionImportance.Critical, ResponseScale.Ternary, 25, true, 0.8m, 0.7m, 2, createdBy),
            Crit(d4Id, "C4.3", "Firmas digitales", "Soporta firma digital para autenticidad.", CriterionImportance.Desirable, ResponseScale.Ternary, 20, false, 0.6m, 0.5m, 3, createdBy),
            Crit(d4Id, "C4.4", "Copias de respaldo y replicación", "Implementa estrategias de backup y replicación geográfica.", CriterionImportance.Critical, ResponseScale.FiveLevel, 25, true, 0.85m, 0.8m, 4, createdBy),
        };

        // D5 - Acceso, interoperabilidad y portabilidad
        var d5Id = Guid.NewGuid();
        var d5 = new HeiDimension { Id = d5Id, HeiModelVersionId = versionId, Name = "Acceso, interoperabilidad y portabilidad", Code = "D5", Description = "Evalúa los mecanismos de acceso, interoperabilidad y portabilidad de datos.", Weight = 14, SortOrder = 5, CreatedBy = createdBy };
        var d5c = new List<HeiCriterion>
        {
            Crit(d5Id, "C5.1", "API de acceso estandarizada", "Ofrece APIs documentadas para acceso programático.", CriterionImportance.Critical, ResponseScale.Ternary, 30, true, 0.7m, 0.6m, 1, createdBy),
            Crit(d5Id, "C5.2", "Exportación DIP", "Permite generar paquetes de diseminación (DIP).", CriterionImportance.Critical, ResponseScale.Ternary, 25, false, 0.7m, 0.6m, 2, createdBy),
            Crit(d5Id, "C5.3", "Interoperabilidad con otros sistemas", "Soporta protocolos de interoperabilidad (OAI-PMH, etc.).", CriterionImportance.Desirable, ResponseScale.FiveLevel, 25, false, 0.5m, 0.5m, 3, createdBy),
            Crit(d5Id, "C5.4", "Portabilidad de datos", "Permite la extracción completa de datos para migración.", CriterionImportance.Gate, ResponseScale.Binary, 20, true, 0.9m, 0.8m, 4, createdBy),
        };

        // D6 - Seguridad y gestión de riesgos
        var d6Id = Guid.NewGuid();
        var d6 = new HeiDimension { Id = d6Id, HeiModelVersionId = versionId, Name = "Seguridad y gestión de riesgos", Code = "D6", Description = "Evalúa los controles de seguridad y la gestión de riesgos.", Weight = 12, SortOrder = 6, CreatedBy = createdBy };
        var d6c = new List<HeiCriterion>
        {
            Crit(d6Id, "C6.1", "Control de acceso y autenticación", "Implementa autenticación robusta y control de acceso granular.", CriterionImportance.Gate, ResponseScale.Binary, 30, true, 0.9m, 0.8m, 1, createdBy),
            Crit(d6Id, "C6.2", "Auditoría y trazabilidad", "Registra todas las acciones sobre los objetos con trazabilidad.", CriterionImportance.Critical, ResponseScale.Ternary, 25, true, 0.8m, 0.7m, 2, createdBy),
            Crit(d6Id, "C6.3", "Plan de recuperación ante desastres", "Cuenta con plan documentado de recuperación ante desastres.", CriterionImportance.Critical, ResponseScale.Ternary, 25, true, 0.8m, 0.7m, 3, createdBy),
            Crit(d6Id, "C6.4", "Cifrado de datos", "Soporta cifrado de datos en reposo y en tránsito.", CriterionImportance.Desirable, ResponseScale.FiveLevel, 20, false, 0.6m, 0.5m, 4, createdBy),
        };

        // Construir evidence requirements y templates para cada dimensión
        foreach (var (dim, criteria) in new[] { (d1, d1c), (d2, d2c), (d3, d3c), (d4, d4c), (d5, d5c), (d6, d6c) })
        {
            var reqs = new List<HeiEvidenceRequirement>();
            var templates = new List<RecommendationTemplate>();

            foreach (var c in criteria)
            {
                if (c.RequiresEvidence)
                {
                    reqs.Add(new HeiEvidenceRequirement
                    {
                        Id = Guid.NewGuid(), HeiCriterionId = c.Id,
                        Description = $"Evidencia para: {c.Name}",
                        ExpectedType = EvidenceType.Document, IsMandatory = true, CreatedBy = createdBy
                    });
                }
                // Template de recomendación cuando el puntaje es bajo
                templates.Add(new RecommendationTemplate
                {
                    Id = Guid.NewGuid(), HeiCriterionId = c.Id,
                    ThresholdBelow = 50,
                    Title = $"Mejorar: {c.Name}",
                    Description = $"El criterio '{c.Name}' obtuvo un puntaje inferior al 50%. Se recomienda implementar acciones correctivas para cumplir con: {c.Description}",
                    Priority = c.Importance == CriterionImportance.Gate ? RecommendationPriority.Critical : RecommendationPriority.High,
                    CreatedBy = createdBy
                });
            }
            result.Add(new DimData(dim, criteria, reqs, templates));
        }

        return result;
    }

    private static HeiCriterion Crit(Guid dimId, string code, string name, string desc, CriterionImportance importance, ResponseScale scale, decimal weight, bool requiresEvidence, decimal impact, decimal probability, int order, string createdBy)
    {
        return new HeiCriterion
        {
            Id = Guid.NewGuid(), HeiDimensionId = dimId, Code = code, Name = name, Description = desc,
            Importance = importance, EvaluationMethod = EvaluationMethod.Manual, ResponseScale = scale,
            Weight = weight, RequiresEvidence = requiresEvidence, ImpactFactor = impact, ProbabilityFactor = probability,
            SortOrder = order, CreatedBy = createdBy
        };
    }
}
