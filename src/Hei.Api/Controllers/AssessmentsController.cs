// src/Hei.Api/Controllers/AssessmentsController.cs
using Hei.Application.DTOs.Assessments;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/assessments")]
[Authorize]
public class AssessmentsController : ControllerBase
{
    private readonly IAssessmentService _service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public AssessmentsController(IAssessmentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AssessmentDto>>>> GetAll(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<List<AssessmentDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Create([FromBody] CreateAssessmentRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, UserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost("{id:guid}/start")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Start(Guid id, CancellationToken ct)
    {
        var result = await _service.StartAsync(id, UserId, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost("{id:guid}/submit-review")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> SubmitForReview(Guid id, CancellationToken ct)
    {
        var result = await _service.SubmitForReviewAsync(id, UserId, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost("{id:guid}/close")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Reviewer}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Close(Guid id, CancellationToken ct)
    {
        var result = await _service.CloseAsync(id, UserId, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await _service.CancelAsync(id, UserId, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }

    [HttpPost("{id:guid}/assign-reviewer")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> AssignReviewer(Guid id, [FromBody] AssignReviewerRequest request, CancellationToken ct)
    {
        var result = await _service.AssignReviewerAsync(id, request, UserId, ct);
        return Ok(ApiResponse<AssessmentDto>.Ok(result));
    }
}
