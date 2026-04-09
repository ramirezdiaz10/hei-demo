// src/Hei.Api/Controllers/EvidenceController.cs
using Hei.Application.DTOs.Evidence;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/evidence")]
[Authorize]
public class EvidenceController : ControllerBase
{
    private readonly IEvidenceService _service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public EvidenceController(IEvidenceService service) => _service = service;

    [HttpGet("by-response/{responseId:guid}")]
    public async Task<ActionResult<ApiResponse<List<EvidenceItemDto>>>> GetByResponse(Guid responseId, CancellationToken ct)
    {
        var result = await _service.GetByResponseAsync(responseId, ct);
        return Ok(ApiResponse<List<EvidenceItemDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    [RequestSizeLimit(52_428_800)] // 50 MB
    public async Task<ActionResult<ApiResponse<EvidenceItemDto>>> Upload(
        [FromForm] Guid assessmentResponseId,
        [FromForm] string evidenceType,
        [FromForm] string? description,
        IFormFile file,
        CancellationToken ct)
    {
        var request = new UploadEvidenceRequest
        {
            AssessmentResponseId = assessmentResponseId,
            EvidenceType = evidenceType,
            Description = description
        };

        using var stream = file.OpenReadStream();
        var result = await _service.UploadAsync(request, stream, file.FileName, file.ContentType, file.Length, UserId, ct);
        return Ok(ApiResponse<EvidenceItemDto>.Ok(result, "Evidencia subida exitosamente."));
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var (stream, fileName, contentType) = await _service.DownloadAsync(id, ct);
        return File(stream, contentType, fileName);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, UserId, ct);
        return Ok(ApiResponse.Ok("Evidencia eliminada."));
    }
}
