// src/Hei.Api/Controllers/ScoresController.cs
using Hei.Application.DTOs.Scoring;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/scores")]
[Authorize]
public class ScoresController : ControllerBase
{
    private readonly IScoringService _service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public ScoresController(IScoringService service) => _service = service;

    [HttpGet("by-assessment/{assessmentId:guid}")]
    public async Task<ActionResult<ApiResponse<AssessmentScoreDto>>> GetByAssessment(Guid assessmentId, CancellationToken ct)
    {
        var result = await _service.GetByAssessmentAsync(assessmentId, ct);
        if (result == null)
            return NotFound(ApiResponse<AssessmentScoreDto>.Fail("No se ha calculado el puntaje aún."));
        return Ok(ApiResponse<AssessmentScoreDto>.Ok(result));
    }

    [HttpPost("calculate/{assessmentId:guid}")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator},{HeiConstants.Roles.Reviewer}")]
    public async Task<ActionResult<ApiResponse<AssessmentScoreDto>>> Calculate(Guid assessmentId, CancellationToken ct)
    {
        var result = await _service.CalculateAsync(assessmentId, UserId, ct);
        return Ok(ApiResponse<AssessmentScoreDto>.Ok(result, "Puntaje calculado exitosamente."));
    }
}
