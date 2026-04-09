// src/Hei.Api/Controllers/ResponsesController.cs
using Hei.Application.DTOs.Assessments;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/responses")]
[Authorize]
public class ResponsesController : ControllerBase
{
    private readonly IAssessmentService _service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public ResponsesController(IAssessmentService service) => _service = service;

    [HttpGet("by-assessment/{assessmentId:guid}")]
    public async Task<ActionResult<ApiResponse<List<AssessmentResponseDto>>>> GetByAssessment(Guid assessmentId, CancellationToken ct)
    {
        var result = await _service.GetResponsesAsync(assessmentId, ct);
        return Ok(ApiResponse<List<AssessmentResponseDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<AssessmentResponseDto>>> Submit([FromBody] SubmitResponseRequest request, CancellationToken ct)
    {
        var result = await _service.SubmitResponseAsync(request, UserId, ct);
        return Ok(ApiResponse<AssessmentResponseDto>.Ok(result));
    }
}
