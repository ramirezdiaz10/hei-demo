// src/Hei.Application/DTOs/Evidence/EvidenceDto.cs
namespace Hei.Application.DTOs.Evidence;

public class EvidenceItemDto
{
    public Guid Id { get; set; }
    public Guid AssessmentResponseId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string EvidenceType { get; set; } = string.Empty;
    public string HashAlgorithm { get; set; } = string.Empty;
    public string HashValue { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int VersionCount { get; set; }
}

public class UploadEvidenceRequest
{
    public Guid AssessmentResponseId { get; set; }
    public string EvidenceType { get; set; } = string.Empty;
    public string? Description { get; set; }
}
