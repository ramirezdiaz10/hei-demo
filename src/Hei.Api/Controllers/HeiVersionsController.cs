// src/Hei.Api/Controllers/HeiVersionsController.cs
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/hei/versions")]
[Authorize]
public class HeiVersionsController : ControllerBase
{
    private readonly ICatalogService _catalog;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public HeiVersionsController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet("by-model/{modelId:guid}")]
    public async Task<ActionResult<ApiResponse<List<HeiModelVersionDto>>>> GetByModel(Guid modelId, CancellationToken ct)
    {
        var result = await _catalog.GetVersionsAsync(modelId, ct);
        return Ok(ApiResponse<List<HeiModelVersionDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<HeiModelVersionDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _catalog.GetVersionByIdAsync(id, ct);
        return Ok(ApiResponse<HeiModelVersionDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<HeiModelVersionDto>>> Create([FromBody] CreateHeiModelVersionRequest request, CancellationToken ct)
    {
        var result = await _catalog.CreateVersionAsync(request, UserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<HeiModelVersionDto>.Ok(result));
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<HeiModelVersionDto>>> Publish(Guid id, CancellationToken ct)
    {
        var result = await _catalog.PublishVersionAsync(id, UserId, ct);
        return Ok(ApiResponse<HeiModelVersionDto>.Ok(result, "Versión publicada exitosamente."));
    }
}
