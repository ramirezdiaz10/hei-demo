// src/Hei.Application/DTOs/Solutions/SolutionDto.cs
namespace Hei.Application.DTOs.Solutions;

public class SolutionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public string? LicenseType { get; set; }
    public int AssessmentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateSolutionRequest
{
    public string Name { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public string? LicenseType { get; set; }
}

public class UpdateSolutionRequest
{
    public string Name { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public string? LicenseType { get; set; }
}
