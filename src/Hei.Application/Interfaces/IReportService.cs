// src/Hei.Application/Interfaces/IReportService.cs
using Hei.Application.DTOs.Reports;

namespace Hei.Application.Interfaces;

public interface IReportService
{
    Task<AssessmentReportDto> GenerateReportAsync(Guid assessmentId, CancellationToken ct = default);
}
