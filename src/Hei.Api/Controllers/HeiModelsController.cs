// src/Hei.Api/Controllers/HeiModelsController.cs
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/hei/models")]
[Authorize]
public class HeiModelsController : ControllerBase
{
    private readonly ICatalogService _catalog;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public HeiModelsController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<HeiModelDto>>>> GetAll(CancellationToken ct)
    {
        var result = await _catalog.GetModelsAsync(ct);
        return Ok(ApiResponse<List<HeiModelDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<HeiModelDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _catalog.GetModelByIdAsync(id, ct);
        return Ok(ApiResponse<HeiModelDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<HeiModelDto>>> Create([FromBody] CreateHeiModelRequest request, CancellationToken ct)
    {
        var result = await _catalog.CreateModelAsync(request, UserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<HeiModelDto>.Ok(result));
    }
}
