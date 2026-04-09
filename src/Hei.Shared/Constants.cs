// src/Hei.Shared/Constants.cs
namespace Hei.Shared;

/// <summary>Constantes del sistema.</summary>
public static class HeiConstants
{
    /// <summary>Roles del sistema.</summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Evaluator = "Evaluator";
        public const string Reviewer = "Reviewer";
        public const string Auditor = "Auditor";
        public const string ExecutiveReader = "ExecutiveReader";
    }

    /// <summary>Configuración JWT.</summary>
    public static class Jwt
    {
        public const string SectionName = "Jwt";
    }

    /// <summary>Configuración de almacenamiento de archivos.</summary>
    public static class FileStorage
    {
        public const string SectionName = "FileStorage";
        public const string DefaultBasePath = "uploads";
    }
}
