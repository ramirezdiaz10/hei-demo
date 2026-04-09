// src/Hei.Infrastructure/Data/Seed/DemoDataSeeder.cs
// Seeder de datos de demostración: 8 soluciones, 22 evaluaciones, ~528 respuestas,
// evidencias, scores, recomendaciones y auditoría con escenarios realistas.
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Services;
using Hei.Domain.ValueObjects;
using Hei.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hei.Infrastructure.Data.Seed;

/// <summary>Genera un dataset de demostración completo para el sistema HEI.</summary>
public class DemoDataSeeder
{
    private readonly IServiceProvider _sp;
    private HeiDbContext _ctx = null!;

    // IDs de usuarios (se asignan al crear)
    private string _adminId = "";
    private string _eval1Id = "";
    private string _eval2Id = "";
    private string _rev1Id = "";
    private string _rev2Id = "";

    // Datos del modelo cargados del seed base
    private Guid _versionId;
    private readonly List<DimInfo> _dims = new();

    public DemoDataSeeder(IServiceProvider sp) => _sp = sp;

    // ---------- PUNTO DE ENTRADA ----------

    public async Task SeedAsync()
    {
        _ctx = _sp.GetRequiredService<HeiDbContext>();

        // Solo ejecutar si no hay soluciones (idempotente)
        if (await _ctx.Solutions.AnyAsync()) return;

        // Cargar modelo base (ya sembrado por HeiDataSeeder)
        var version = await _ctx.HeiModelVersions
            .FirstOrDefaultAsync(v => v.Status == ModelVersionStatus.Published);
        if (version == null) return;
        _versionId = version.Id;

        await LoadDimensionsAndCriteriaAsync();
        await CreateUsersAsync();
        await CreateSolutionsAndAssessmentsAsync();
        await _ctx.SaveChangesAsync();
    }

    // ---------- USUARIOS ----------

    private async Task CreateUsersAsync()
    {
        var um = _sp.GetRequiredService<UserManager<ApplicationUser>>();

        // Admin ya existe
        var admin = await um.FindByEmailAsync("admin@hei.local");
        _adminId = admin!.Id;

        _eval1Id = await EnsureUser(um, "evaluador1@hei.local", "María García Fernández", "Eval123!", "Evaluator");
        _eval2Id = await EnsureUser(um, "evaluador2@hei.local", "Carlos López Martínez", "Eval123!", "Evaluator");
        _rev1Id = await EnsureUser(um, "revisor1@hei.local", "Ana Rodríguez Sánchez", "Rev123!!", "Reviewer");
        _rev2Id = await EnsureUser(um, "revisor2@hei.local", "Pedro Jiménez Torres", "Rev123!!", "Reviewer");
    }

    private static async Task<string> EnsureUser(UserManager<ApplicationUser> um, string email, string name, string pass, string role)
    {
        var existing = await um.FindByEmailAsync(email);
        if (existing != null) return existing.Id;

        var user = new ApplicationUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true, IsActive = true };
        var result = await um.CreateAsync(user, pass);
        if (result.Succeeded) await um.AddToRoleAsync(user, role);
        return user.Id;
    }

    // ---------- MODELO ----------

    private async Task LoadDimensionsAndCriteriaAsync()
    {
        var dims = await _ctx.HeiDimensions
            .Where(d => d.HeiModelVersionId == _versionId)
            .OrderBy(d => d.SortOrder)
            .ToListAsync();

        foreach (var dim in dims)
        {
            var criteria = await _ctx.HeiCriteria
                .Where(c => c.HeiDimensionId == dim.Id)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            _dims.Add(new DimInfo(dim, criteria));
        }
    }

    private record DimInfo(HeiDimension Dimension, List<HeiCriterion> Criteria);

    // ---------- SOLUCIONES Y EVALUACIONES ----------

    private async Task CreateSolutionsAndAssessmentsAsync()
    {
        // ========== 8 SOLUCIONES ==========
        var solutions = CreateSolutions();
        _ctx.Solutions.AddRange(solutions);
        await _ctx.SaveChangesAsync(); // guardar para obtener IDs

        var sol = solutions.ToDictionary(s => s.Name);

        // ========== 22 EVALUACIONES ==========
        var assessments = DefineAssessments(sol);

        foreach (var def in assessments)
        {
            await CreateAssessmentWithData(def);
        }
    }

    private List<Solution> CreateSolutions()
    {
        const string by = "demo-seed";
        return new List<Solution>
        {
            new()
            {
                Id = Guid.NewGuid(), Name = "Archivematica", Vendor = "Artefactual Systems",
                Version = "1.15.1", Description = "Sistema de preservación digital de código abierto que cumple con el estándar OAIS (ISO 14721). Procesa SIP, genera AIP y soporta DIP. Integración con herramientas de identificación de formatos, fixity checks y migración.",
                WebsiteUrl = "https://archivematica.org", LicenseType = "Open Source (AGPL-3.0)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "Preservica", Vendor = "Preservica Ltd.",
                Version = "6.8", Description = "Plataforma empresarial de preservación digital en la nube. Ofrece gestión activa de preservación, migración de formatos automatizada, workflows de ingesta y acceso, reportes de cumplimiento y monitoreo de riesgos de formato.",
                WebsiteUrl = "https://preservica.com", LicenseType = "Comercial (SaaS/On-Premise)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "Rosetta", Vendor = "Clarivate / Ex Libris",
                Version = "7.3", Description = "Sistema de preservación digital empresarial orientado a bibliotecas y archivos. Soporta OAIS, PREMIS, Dublin Core, workflows configurables de ingesta, preservación y acceso. Modelo híbrido de despliegue.",
                WebsiteUrl = "https://exlibrisgroup.com/rosetta", LicenseType = "Comercial (Licencia perpetua + soporte)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "DSpace", Vendor = "LYRASIS / DuraSpace",
                Version = "7.6.1", Description = "Repositorio digital de código abierto ampliamente utilizado por universidades y centros de investigación. Gestión de metadatos Dublin Core, OAI-PMH, acceso web, pero capacidades limitadas de preservación activa.",
                WebsiteUrl = "https://dspace.lyrasis.org", LicenseType = "Open Source (BSD)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "RODA", Vendor = "KEEP SOLUTIONS",
                Version = "5.2", Description = "Repositorio digital de preservación a largo plazo conforme a OAIS. Soporta ingesta basada en E-ARK SIP, fixity checks, planes de preservación, acceso DIP y reportes de riesgo. Despliegue on-premise con Docker.",
                WebsiteUrl = "https://roda-community.org", LicenseType = "Open Source (LGPL-3.0)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "Fedora Repository", Vendor = "Fedora / LYRASIS",
                Version = "6.5", Description = "Framework de repositorio digital flexible y extensible. Proporciona almacenamiento de objetos digitales, gestión de metadatos RDF, versionado, y APIs RESTful. Requiere integración con herramientas externas para preservación completa.",
                WebsiteUrl = "https://fedora.lyrasis.org", LicenseType = "Open Source (Apache-2.0)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "Alfresco Content Services", Vendor = "Hyland Software",
                Version = "23.2", Description = "Plataforma empresarial de gestión de contenido (ECM). Orientada a gestión documental corporativa con workflows, control de versiones y gobernanza de información. Capacidades de preservación digital limitadas sin módulos adicionales.",
                WebsiteUrl = "https://alfresco.com", LicenseType = "Comercial (Enterprise) / Open Source (Community)", CreatedBy = by
            },
            new()
            {
                Id = Guid.NewGuid(), Name = "CONTENTdm", Vendor = "OCLC",
                Version = "6.12", Description = "Sistema de gestión de colecciones digitales orientado a bibliotecas y archivos. Fuerte en catalogación y acceso público. Soporta metadatos Dublin Core, exhibiciones digitales, pero preservación digital básica.",
                WebsiteUrl = "https://oclc.org/contentdm", LicenseType = "Comercial (SaaS)", CreatedBy = by
            },
        };
    }

    // ---------- DEFINICIONES DE EVALUACIONES ----------

    private List<AssessmentDef> DefineAssessments(Dictionary<string, Solution> sol)
    {
        // Perfiles de respuesta: 24 valores crudos en orden D1(C1.1-C1.4), D2(C2.1-C2.4), ... D6(C6.1-C6.4)
        // Escalas: Bin, Ter, 5Lv, Ter | Bin, Ter, Bin, 5Lv | Ter, Bin, Ter, 5Lv | Bin, Ter, Ter, 5Lv | Ter, Ter, 5Lv, Bin | Bin, Ter, Ter, 5Lv

        return new List<AssessmentDef>
        {
            // #1 — Archivematica para Archivo Nacional — Excelente, mucha evidencia, on-premise
            new("Evaluación integral — Archivo Nacional de Documentación Histórica",
                sol["Archivematica"], _eval1Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 15, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 5, 1,  1, 1, 1, 5,  1, 1, 1, 5,  1, 1, 1, 5,  1, 1, 4, 1,  1, 1, 1, 4 },
                EvidenceLevel: 3, // máxima evidencia
                "Evaluación completa de Archivematica como sistema primario de preservación del Archivo Nacional."),

            // #2 — Preservica para Biblioteca Nacional Digital — Aceptable, cloud, biblioteca
            new("Evaluación para Biblioteca Nacional Digital",
                sol["Preservica"], _eval2Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 10, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 12, 20, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 4, 0.5m,  1, 1, 1, 3,  1, 1, 0.5m, 4,  1, 0.5m, 0.5m, 3,  1, 1, 3, 1,  1, 1, 0.5m, 3 },
                EvidenceLevel: 2,
                "Evaluación de Preservica como solución SaaS para digitalización y preservación de fondos patrimoniales."),

            // #3 — Rosetta para Universidad — 1 gate fallido, híbrida
            new("Evaluación — Repositorio Universidad Complutense",
                sol["Rosetta"], _eval1Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 8, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 30, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  0.5m, 0, 1, 4,  1, 1, 0.5m, 4,  1, 1, 3, 1,  1, 1, 0.5m, 3 },
                EvidenceLevel: 2,
                "Evaluación de Rosetta para repositorio híbrido de producción académica y fondos especiales."),

            // #4 — DSpace para Repositorio de Tesis — No apta, múltiples gates fallidos, biblioteca
            new("Evaluación — Repositorio de Tesis Doctorales UNED",
                sol["DSpace"], _eval2Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 0, 0.5m, 2, 0.5m,  0, 0.5m, 0, 2,  0.5m, 0, 0.5m, 2,  0, 0.5m, 0, 2,  0.5m, 0.5m, 3, 0,  1, 0.5m, 0.5m, 2 },
                EvidenceLevel: 1,
                "DSpace evaluado como sistema de preservación a largo plazo para tesis doctorales."),

            // #5 — RODA para Archivo Histórico Municipal — Excelente, gobierno, on-premise
            new("Evaluación — Archivo Histórico Municipal de Barcelona",
                sol["RODA"], _eval1Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 5,  1, 1, 1, 4,  1, 1, 0.5m, 4,  1, 1, 4, 1,  1, 1, 1, 4 },
                EvidenceLevel: 3,
                "RODA evaluado como sistema de preservación para documentación municipal y fondos históricos."),

            // #6 — Alfresco para Corporación Financiera — No apta, enterprise, recomendaciones críticas
            new("Evaluación — Corporación Financiera Nacional S.A.",
                sol["Alfresco Content Services"], _eval2Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 0, 0.5m, 2, 0,  0, 0, 0, 1,  0, 0, 0.5m, 2,  0, 0.5m, 0, 1,  0.5m, 0.5m, 2, 0,  1, 0.5m, 0.5m, 2 },
                EvidenceLevel: 1,
                "Alfresco evaluado como sistema de preservación para documentación regulatoria financiera."),

            // #7 — CONTENTdm para Museo — Conditional, recomendaciones menores
            new("Evaluación — Museo de Arte Contemporáneo de Castilla y León",
                sol["CONTENTdm"], _eval1Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 10, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 0.5m, 3, 0.5m,  1, 0.5m, 1, 3,  0.5m, 1, 0.5m, 3,  1, 0.5m, 0.5m, 3,  0.5m, 0.5m, 3, 1,  1, 0.5m, 0.5m, 3 },
                EvidenceLevel: 2,
                "CONTENTdm evaluado para gestión y preservación de colecciones artísticas digitalizadas."),

            // #8 — Fedora para Centro de Investigación — Alta madurez metadatos, débil seguridad
            new("Evaluación — Centro Nacional de Investigaciones Oncológicas",
                sol["Fedora Repository"], _eval2Id, _rev1Id, AssessmentStatus.Closed,
                new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 30, 0, 0, 0, DateTimeKind.Utc),
                //                      D1 ok           D2 ok           D3 excelente     D4 medio         D5 bueno        D6 débil
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  1, 1, 1, 5,  1, 0.5m, 0.5m, 3,  1, 1, 4, 1,  0, 0.5m, 0, 2 },
                EvidenceLevel: 2,
                "Fedora evaluado para repositorio de datos de investigación oncológica y ensayos clínicos."),

            // #9 — Archivematica para Ministerio de Cultura — Fuerte seguridad, débil integridad
            new("Evaluación — Ministerio de Cultura y Deporte",
                sol["Archivematica"], _eval1Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 11, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 30, 0, 0, 0, DateTimeKind.Utc),
                //                      D1 ok           D2 medio        D3 medio         D4 débil         D5 medio        D6 excelente
                new decimal[] { 1, 1, 4, 1,  1, 0.5m, 1, 3,  0.5m, 1, 0.5m, 3,  0, 0.5m, 0.5m, 2,  0.5m, 0.5m, 3, 1,  1, 1, 1, 5 },
                EvidenceLevel: 2,
                "Archivematica evaluado para la Subdirección de Archivos Estatales del Ministerio."),

            // #10 — Preservica para Empresa Audiovisual — Cerrada, enterprise, cloud
            new("Evaluación — Productora Audiovisual Mediterráneo Films",
                sol["Preservica"], _eval2Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  1, 1, 1, 4,  1, 1, 0.5m, 4,  1, 0.5m, 3, 1,  1, 1, 1, 4 },
                EvidenceLevel: 2,
                "Preservica evaluado para preservación de masters audiovisuales y material de producción."),

            // #11 — RODA para Tribunal Supremo — En revisión, gobierno
            new("Evaluación — Tribunal Supremo de Justicia",
                sol["RODA"], _eval1Id, _rev1Id, AssessmentStatus.UnderReview,
                new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), null,
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  1, 1, 1, 4,  1, 1, 0.5m, 4,  1, 1, 4, 1,  1, 1, 1, 4 },
                EvidenceLevel: 2,
                "RODA evaluado para archivo judicial digital y expedientes electrónicos del Tribunal Supremo."),

            // #12 — DSpace para Universidad Politécnica — En progreso, evidencia insuficiente
            new("Evaluación — Universidad Politécnica de Madrid",
                sol["DSpace"], _eval2Id, null, AssessmentStatus.InProgress,
                new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), null,
                // Solo 16 de 24 criterios respondidos (últimos 8 vacíos → se rellenan con -1 como marcador de no respondido)
                new decimal[] { 1, 0.5m, 3, 0.5m,  1, 0.5m, 1, 3,  0.5m, 1, 0.5m, 3,  1, 0.5m, 0.5m, 3,  -1, -1, -1, -1,  -1, -1, -1, -1 },
                EvidenceLevel: 0,
                "DSpace evaluado como candidato para repositorio institucional de la UPM."),

            // #13 — Rosetta para Banco Central — En progreso, enterprise
            new("Evaluación — Banco Central Europeo (sucursal Madrid)",
                sol["Rosetta"], _eval1Id, null, AssessmentStatus.InProgress,
                new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), null,
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  -1, -1, -1, -1,  -1, -1, -1, -1,  -1, -1, -1, -1,  -1, -1, -1, -1 },
                EvidenceLevel: 1,
                "Rosetta evaluado para gestión documental regulatoria y archivo de comunicaciones oficiales del BCE."),

            // #14 — Archivematica para ONG — Draft
            new("Evaluación — ONG Memoria y Derechos Humanos",
                sol["Archivematica"], _eval2Id, null, AssessmentStatus.Draft,
                null, null,
                Array.Empty<decimal>(), // sin respuestas
                EvidenceLevel: 0,
                "Evaluación planificada de Archivematica para archivo digital de testimonios y documentación de DDHH."),

            // #15 — Preservica para Filmoteca — Draft
            new("Evaluación — Filmoteca Española",
                sol["Preservica"], _eval1Id, null, AssessmentStatus.Draft,
                null, null,
                Array.Empty<decimal>(),
                EvidenceLevel: 0,
                "Evaluación planificada de Preservica para preservación del patrimonio cinematográfico español."),

            // #16 — Fedora para Hospital — En progreso, hybrid
            new("Evaluación — Hospital Universitario La Paz",
                sol["Fedora Repository"], _eval2Id, null, AssessmentStatus.InProgress,
                new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), null,
                new decimal[] { 1, 1, 3, 0.5m,  1, 0.5m, 1, 3,  0.5m, 1, 0.5m, 3,  1, 0.5m, 0.5m, 3,  0.5m, 0.5m, 3, 1,  -1, -1, -1, -1 },
                EvidenceLevel: 1,
                "Fedora evaluado para repositorio de imágenes médicas y datos clínicos de investigación."),

            // #17 — CONTENTdm para Archivo Provincial — Cerrada, gobierno, conditional
            new("Evaluación — Archivo Provincial de Toledo",
                sol["CONTENTdm"], _eval2Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 4, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 6, 30, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 0.5m, 3, 0.5m,  1, 0.5m, 1, 2,  0.5m, 1, 0.5m, 3,  1, 0.5m, 0, 3,  0.5m, 0.5m, 3, 1,  1, 0.5m, 0.5m, 3 },
                EvidenceLevel: 1,
                "CONTENTdm evaluado para digitalización y acceso a fondos documentales del Archivo Provincial."),

            // #18 — Alfresco para Aseguradora — En revisión, enterprise
            new("Evaluación — Aseguradora Ibérica de Riesgos S.A.",
                sol["Alfresco Content Services"], _eval1Id, _rev1Id, AssessmentStatus.UnderReview,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), null,
                new decimal[] { 1, 0.5m, 3, 0.5m,  0, 0.5m, 1, 2,  0.5m, 0, 0.5m, 2,  1, 0.5m, 0.5m, 2,  0.5m, 0.5m, 2, 0,  1, 0.5m, 0.5m, 3 },
                EvidenceLevel: 1,
                "Alfresco evaluado para gestión documental de pólizas y siniestros con requisitos de preservación."),

            // #19 — RODA para UNESCO — Excelente, mucha evidencia
            new("Evaluación — Centro de Documentación UNESCO Madrid",
                sol["RODA"], _eval1Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 5, 31, 0, 0, 0, DateTimeKind.Utc),
                new decimal[] { 1, 1, 5, 1,  1, 1, 1, 4,  1, 1, 1, 5,  1, 1, 1, 4,  1, 1, 5, 1,  1, 1, 1, 5 },
                EvidenceLevel: 3,
                "RODA evaluado como sistema de preservación para documentación patrimonial de UNESCO."),

            // #20 — Preservica para Agencia Espacial — 1 gate fallido, cloud
            new("Evaluación — Agencia Espacial Europea (ESAC)",
                sol["Preservica"], _eval2Id, _rev2Id, AssessmentStatus.Closed,
                new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 31, 0, 0, 0, DateTimeKind.Utc),
                //                      D1 ok           D2 ok           D3 ok            D4 gate fall     D5 ok           D6 ok
                new decimal[] { 1, 1, 4, 1,  1, 1, 1, 4,  1, 1, 1, 4,  0, 1, 0.5m, 4,  1, 1, 4, 1,  1, 1, 1, 4 },
                EvidenceLevel: 2,
                "Preservica evaluado para preservación de datos científicos y telemetría espacial del ESAC."),

            // #21 — Archivematica para Ministerio de Educación — Cancelada
            new("Evaluación — Ministerio de Educación (cancelada por reestructuración)",
                sol["Archivematica"], _eval2Id, null, AssessmentStatus.Cancelled,
                new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc), null,
                Array.Empty<decimal>(),
                EvidenceLevel: 0,
                "Evaluación cancelada por reestructuración del departamento de tecnología del Ministerio."),

            // #22 — DSpace para Biblioteca Pública — Draft
            new("Evaluación — Red de Bibliotecas Públicas de Andalucía",
                sol["DSpace"], _eval1Id, null, AssessmentStatus.Draft,
                null, null,
                Array.Empty<decimal>(),
                EvidenceLevel: 0,
                "Evaluación planificada de DSpace para repositorio digital de la Red de Bibliotecas de Andalucía."),
        };
    }

    // ---------- CREACIÓN DE EVALUACIÓN CON DATOS ----------

    private async Task CreateAssessmentWithData(AssessmentDef def)
    {
        var now = DateTime.UtcNow;
        var createdAt = def.StartedAt?.AddDays(-3) ?? now.AddDays(-1);

        var assessment = new Assessment
        {
            Id = Guid.NewGuid(),
            SolutionId = def.Solution.Id,
            HeiModelVersionId = _versionId,
            Title = def.Title,
            Status = def.Status,
            EvaluatorId = def.EvaluatorId,
            ReviewerId = def.ReviewerId,
            StartedAt = def.StartedAt,
            ClosedAt = def.ClosedAt,
            CreatedAt = createdAt,
            CreatedBy = def.EvaluatorId
        };

        _ctx.Assessments.Add(assessment);
        await _ctx.SaveChangesAsync();

        // Auditoría: creación
        AddAudit(AuditAction.Created, "Assessment", assessment.Id.ToString(), def.EvaluatorId, "María García Fernández", createdAt);

        if (def.StartedAt.HasValue)
            AddAudit(AuditAction.StatusChanged, "Assessment", assessment.Id.ToString(), def.EvaluatorId, "Evaluador", def.StartedAt.Value, newValues: "{\"Status\":\"InProgress\"}");

        // Sin respuestas → solo Draft/Cancelled
        if (def.RawValues.Length == 0) return;

        // Crear respuestas
        var allCriteria = _dims.SelectMany(d => d.Criteria).ToList();
        var responses = new List<AssessmentResponse>();

        for (int i = 0; i < allCriteria.Count && i < def.RawValues.Length; i++)
        {
            if (def.RawValues[i] < 0) continue; // -1 = no respondido

            var crit = allCriteria[i];
            var raw = def.RawValues[i];
            var normalized = Score.Normalize(raw, crit.ResponseScale);
            var respondedAt = (def.StartedAt ?? createdAt).AddDays(1 + i);

            var response = new AssessmentResponse
            {
                Id = Guid.NewGuid(),
                AssessmentId = assessment.Id,
                HeiCriterionId = crit.Id,
                RawValue = raw,
                NormalizedValue = normalized,
                Justification = GenerateJustification(crit, normalized),
                Notes = normalized < 50 ? $"Requiere atención: {crit.Name}" : null,
                RespondedAt = respondedAt,
                CreatedAt = respondedAt,
                CreatedBy = def.EvaluatorId
            };
            responses.Add(response);
        }

        _ctx.AssessmentResponses.AddRange(responses);
        await _ctx.SaveChangesAsync();

        // Evidencias
        if (def.EvidenceLevel > 0)
        {
            CreateEvidence(responses, def.EvidenceLevel, def.EvaluatorId, def.StartedAt ?? createdAt);
        }

        // Scores (solo para evaluaciones con respuestas completas: Closed, UnderReview)
        if (def.Status is AssessmentStatus.Closed or AssessmentStatus.UnderReview)
        {
            var score = CalculateAndCreateScore(assessment, responses, def.ClosedAt ?? now);
            _ctx.AssessmentScores.Add(score);
            await _ctx.SaveChangesAsync();

            AddAudit(AuditAction.ScoreCalculated, "Assessment", assessment.Id.ToString(), def.EvaluatorId, "Sistema", score.CalculatedAt,
                newValues: $"{{\"GlobalScore\":{score.GlobalScore:F2},\"Classification\":\"{score.Classification}\"}}");

            // Recomendaciones
            CreateRecommendations(assessment, responses, def.EvaluatorId, def.ClosedAt ?? now);
        }

        if (def.Status == AssessmentStatus.Closed)
        {
            AddAudit(AuditAction.Closed, "Assessment", assessment.Id.ToString(), def.ReviewerId ?? def.EvaluatorId, "Revisor", def.ClosedAt!.Value);
        }
    }

    // ---------- SCORING ----------

    private AssessmentScore CalculateAndCreateScore(Assessment assessment, List<AssessmentResponse> responses, DateTime calcDate)
    {
        var allCriteria = _dims.SelectMany(d => d.Criteria).ToList();
        var responseMap = responses.ToDictionary(r => r.HeiCriterionId);

        // Scores por dimensión
        var dimScores = new List<AssessmentDimensionScore>();
        var globalDimData = new List<(decimal DimensionScore, decimal DimensionWeight)>();

        foreach (var dim in _dims)
        {
            var criterionScores = new List<(decimal NormalizedScore, decimal Weight)>();
            int evaluated = 0;

            foreach (var crit in dim.Criteria)
            {
                if (responseMap.TryGetValue(crit.Id, out var resp))
                {
                    criterionScores.Add((resp.NormalizedValue, crit.Weight));
                    evaluated++;
                }
            }

            var dimScore = ScoringEngine.CalculateDimensionScore(criterionScores);

            var ads = new AssessmentDimensionScore
            {
                Id = Guid.NewGuid(),
                HeiDimensionId = dim.Dimension.Id,
                DimensionScore = Math.Round(dimScore, 2),
                WeightUsed = dim.Dimension.Weight,
                CriteriaEvaluatedCount = evaluated,
                CriteriaTotalCount = dim.Criteria.Count,
                CreatedAt = calcDate,
                CreatedBy = "scoring-engine"
            };
            dimScores.Add(ads);
            globalDimData.Add((dimScore, dim.Dimension.Weight));
        }

        var globalScore = ScoringEngine.CalculateGlobalScore(globalDimData);

        // Gates
        var gateData = allCriteria
            .Where(c => c.Importance == CriterionImportance.Gate)
            .Select(c => (Criterion: c, NormalizedScore: responseMap.TryGetValue(c.Id, out var r) ? r.NormalizedValue : 0m))
            .ToList();

        var failedGates = ScoringEngine.GetFailedGates(gateData);

        // Clasificación
        var classification = ScoringEngine.Classify(globalScore, failedGates.Count);

        // Riesgo
        var riskData = allCriteria
            .Where(c => responseMap.ContainsKey(c.Id))
            .Select(c => (responseMap[c.Id].NormalizedValue, c.ImpactFactor, c.ProbabilityFactor))
            .ToList();

        var riskIndex = ScoringEngine.CalculateRiskIndex(riskData);
        var riskLevel = ScoringEngine.ClassifyRisk(riskIndex);

        var score = new AssessmentScore
        {
            Id = Guid.NewGuid(),
            AssessmentId = assessment.Id,
            GlobalScore = Math.Round(globalScore, 2),
            Classification = classification,
            GatesFailedCount = failedGates.Count,
            FailedGatesCodes = string.Join(",", failedGates),
            RiskIndex = Math.Round(riskIndex, 2),
            RiskLevel = riskLevel,
            CalculatedAt = calcDate,
            CreatedAt = calcDate,
            CreatedBy = "scoring-engine"
        };

        foreach (var ds in dimScores)
        {
            ds.AssessmentScoreId = score.Id;
        }

        _ctx.AssessmentDimensionScores.AddRange(dimScores);
        return score;
    }

    // ---------- EVIDENCIAS ----------

    private static readonly (string File, string Mime, EvidenceType Type, long Size)[] EvidenceTemplates =
    {
        ("politica-preservacion-digital.pdf", "application/pdf", EvidenceType.Document, 245_760),
        ("informe-fixity-trimestral.csv", "text/csv", EvidenceType.Export, 89_400),
        ("matriz-roles-permisos.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", EvidenceType.Document, 156_200),
        ("export-audit-log.json", "application/json", EvidenceType.Export, 1_024_000),
        ("perfil-metadatos-premis.xml", "application/xml", EvidenceType.Document, 67_800),
        ("procedimiento-backup.pdf", "application/pdf", EvidenceType.Document, 189_500),
        ("reporte-validacion-checksums.txt", "text/plain", EvidenceType.Export, 34_500),
        ("captura-controles-seguridad.png", "image/png", EvidenceType.Screenshot, 456_700),
        ("certificado-iso-27001.pdf", "application/pdf", EvidenceType.Certificate, 312_000),
        ("plan-recuperacion-desastres.pdf", "application/pdf", EvidenceType.Document, 278_900),
        ("diagrama-arquitectura-oais.png", "image/png", EvidenceType.Screenshot, 523_400),
        ("informe-migracion-formatos.pdf", "application/pdf", EvidenceType.Document, 198_600),
        ("export-sip-estructura.zip", "application/zip", EvidenceType.Export, 2_048_000),
        ("captura-workflow-ingesta.png", "image/png", EvidenceType.Screenshot, 389_200),
        ("politica-acceso-datos.pdf", "application/pdf", EvidenceType.Document, 145_800),
        ("reporte-oai-pmh-harvest.xml", "application/xml", EvidenceType.Export, 567_300),
        ("acreditacion-trustworthy-repository.pdf", "application/pdf", EvidenceType.Certificate, 412_000),
        ("captura-dashboard-monitoreo.png", "image/png", EvidenceType.Screenshot, 478_600),
        ("procedimiento-cadena-custodia.pdf", "application/pdf", EvidenceType.Document, 167_400),
        ("informe-penetration-test.pdf", "application/pdf", EvidenceType.Document, 534_200),
    };

    private void CreateEvidence(List<AssessmentResponse> responses, int level, string userId, DateTime baseDate)
    {
        // level 1: evidencia en criterios Gate; level 2: Gate+Critical; level 3: todos
        var responsesWithEvidence = responses.Where(r =>
        {
            var crit = _dims.SelectMany(d => d.Criteria).First(c => c.Id == r.HeiCriterionId);
            return level switch
            {
                1 => crit.Importance == CriterionImportance.Gate,
                2 => crit.Importance is CriterionImportance.Gate or CriterionImportance.Critical,
                _ => true
            };
        }).ToList();

        int evidIdx = 0;
        foreach (var resp in responsesWithEvidence)
        {
            var evidCount = level >= 3 ? 2 : 1; // nivel 3: 2 evidencias por respuesta
            for (int e = 0; e < evidCount && evidIdx < EvidenceTemplates.Length; e++)
            {
                var tmpl = EvidenceTemplates[evidIdx % EvidenceTemplates.Length];
                var hash = GenerateDeterministicHash(resp.Id, evidIdx);
                var uploadDate = baseDate.AddDays(3 + evidIdx);

                _ctx.EvidenceItems.Add(new EvidenceItem
                {
                    Id = Guid.NewGuid(),
                    AssessmentResponseId = resp.Id,
                    FileName = tmpl.File,
                    StoragePath = $"uploads/{resp.AssessmentId}/{resp.Id}/{tmpl.File}",
                    ContentType = tmpl.Mime,
                    FileSizeBytes = tmpl.Size + (evidIdx * 100), // variación menor
                    EvidenceType = tmpl.Type,
                    HashAlgorithm = "SHA-256",
                    HashValue = hash,
                    Description = $"Evidencia: {tmpl.File}",
                    CreatedAt = uploadDate,
                    CreatedBy = userId
                });

                AddAudit(AuditAction.EvidenceUploaded, "EvidenceItem", resp.Id.ToString(), userId, "Evaluador", uploadDate,
                    newValues: $"{{\"FileName\":\"{tmpl.File}\"}}");

                evidIdx++;
            }
        }
    }

    // ---------- RECOMENDACIONES ----------

    private void CreateRecommendations(Assessment assessment, List<AssessmentResponse> responses, string userId, DateTime date)
    {
        var allCriteria = _dims.SelectMany(d => d.Criteria).ToList();
        var responseMap = responses.ToDictionary(r => r.HeiCriterionId);

        // Cargar templates del contexto
        var templateIds = _ctx.RecommendationTemplates.Select(t => new { t.Id, t.HeiCriterionId, t.ThresholdBelow, t.Priority }).ToList();

        foreach (var crit in allCriteria)
        {
            if (!responseMap.TryGetValue(crit.Id, out var resp)) continue;

            // Generar recomendación si el puntaje está por debajo del threshold del template
            var template = templateIds.FirstOrDefault(t => t.HeiCriterionId == crit.Id && resp.NormalizedValue < t.ThresholdBelow);
            if (template != null)
            {
                _ctx.Recommendations.Add(new Recommendation
                {
                    Id = Guid.NewGuid(),
                    AssessmentId = assessment.Id,
                    HeiCriterionId = crit.Id,
                    Title = $"Mejorar: {crit.Name}",
                    Description = GenerateRecommendationText(crit, resp.NormalizedValue),
                    Priority = DeterminePriority(crit, resp.NormalizedValue),
                    IsAutoGenerated = true,
                    RecommendationTemplateId = template.Id,
                    CreatedAt = date,
                    CreatedBy = userId
                });
            }
            // Recomendaciones adicionales para puntajes medios (50-69) no cubiertas por templates
            else if (resp.NormalizedValue >= 50 && resp.NormalizedValue < 70 && crit.Importance != CriterionImportance.Desirable)
            {
                _ctx.Recommendations.Add(new Recommendation
                {
                    Id = Guid.NewGuid(),
                    AssessmentId = assessment.Id,
                    HeiCriterionId = crit.Id,
                    Title = $"Fortalecer: {crit.Name}",
                    Description = $"El criterio '{crit.Name}' obtuvo {resp.NormalizedValue:F0}%. Si bien cumple parcialmente, se recomienda fortalecer la implementación para alcanzar un nivel óptimo de cumplimiento.",
                    Priority = RecommendationPriority.Medium,
                    IsAutoGenerated = false,
                    CreatedAt = date,
                    CreatedBy = userId
                });
            }
        }
    }

    // ---------- AUDITORÍA ----------

    private void AddAudit(AuditAction action, string entityType, string entityId, string userId, string userName, DateTime timestamp, string? oldValues = null, string? newValues = null)
    {
        _ctx.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            UserId = userId,
            UserName = userName,
            Timestamp = timestamp,
            OldValues = oldValues,
            NewValues = newValues,
            CorrelationId = Guid.NewGuid().ToString("N")[..16],
            IpAddress = "192.168.1." + (10 + Math.Abs(entityId.GetHashCode()) % 240)
        });
    }

    // ---------- HELPERS ----------

    private static string GenerateJustification(HeiCriterion crit, decimal normalized)
    {
        if (normalized >= 100)
            return $"La solución cumple plenamente con el criterio '{crit.Name}'. Se verificó mediante documentación y pruebas directas en el sistema.";
        if (normalized >= 50)
            return $"La solución cumple parcialmente con '{crit.Name}'. Existen capacidades básicas pero se identifican áreas de mejora en la implementación completa.";
        return $"La solución no cumple satisfactoriamente con '{crit.Name}'. No se evidencia implementación suficiente o la funcionalidad es muy limitada respecto a lo requerido.";
    }

    private static string GenerateRecommendationText(HeiCriterion crit, decimal normalized)
    {
        if (normalized == 0)
            return $"ACCIÓN URGENTE: El criterio '{crit.Name}' no se cumple en absoluto. Se debe implementar esta capacidad de forma prioritaria antes de considerar la solución para preservación digital. {crit.Description}";
        return $"El criterio '{crit.Name}' obtuvo solo {normalized:F0}%. Se recomienda: (1) Evaluar las brechas específicas con el proveedor, (2) Definir un plan de implementación con plazos concretos, (3) Verificar disponibilidad de módulos o integraciones complementarias. Referencia: {crit.Description}";
    }

    private static RecommendationPriority DeterminePriority(HeiCriterion crit, decimal normalized)
    {
        if (crit.Importance == CriterionImportance.Gate && normalized == 0) return RecommendationPriority.Critical;
        if (crit.Importance == CriterionImportance.Gate) return RecommendationPriority.High;
        if (normalized == 0) return RecommendationPriority.High;
        if (crit.Importance == CriterionImportance.Critical) return RecommendationPriority.High;
        return RecommendationPriority.Medium;
    }

    private static string GenerateDeterministicHash(Guid id, int index)
    {
        // Hash determinista basado en el ID y el índice para reproducibilidad
        var bytes = id.ToByteArray().Concat(BitConverter.GetBytes(index)).ToArray();
        var hash = System.Security.Cryptography.SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    // ---------- RECORD DE DEFINICIÓN ----------

    private record AssessmentDef(
        string Title,
        Solution Solution,
        string EvaluatorId,
        string? ReviewerId,
        AssessmentStatus Status,
        DateTime? StartedAt,
        DateTime? ClosedAt,
        decimal[] RawValues,
        int EvidenceLevel,
        string Notes);
}
