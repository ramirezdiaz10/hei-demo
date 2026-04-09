// src/Hei.Api/Controllers/ReportsController.cs
using Hei.Application.DTOs.Reports;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service) => _service = service;

    [HttpGet("{assessmentId:guid}")]
    public async Task<ActionResult<ApiResponse<AssessmentReportDto>>> GetReport(Guid assessmentId, CancellationToken ct)
    {
        var result = await _service.GenerateReportAsync(assessmentId, ct);
        return Ok(ApiResponse<AssessmentReportDto>.Ok(result));
    }
}
