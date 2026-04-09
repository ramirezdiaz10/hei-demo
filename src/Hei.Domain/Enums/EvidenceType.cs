// src/Hei.Domain/Enums/EvidenceType.cs
namespace Hei.Domain.Enums;

/// <summary>Tipo de evidencia adjuntada a una respuesta.</summary>
public enum EvidenceType
{
    /// <summary>Documento (PDF, Word, etc.).</summary>
    Document = 0,

    /// <summary>Captura de pantalla.</summary>
    Screenshot = 1,

    /// <summary>Exportación de datos del sistema.</summary>
    Export = 2,

    /// <summary>Certificado o acreditación.</summary>
    Certificate = 3,

    /// <summary>Otro tipo de evidencia.</summary>
    Other = 4
}
