// src/Hei.Api/Controllers/HeiDimensionsController.cs
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/hei/dimensions")]
[Authorize]
public class HeiDimensionsController : ControllerBase
{
    private readonly ICatalogService _catalog;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public HeiDimensionsController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet("by-version/{versionId:guid}")]
    public async Task<ActionResult<ApiResponse<List<HeiDimensionDto>>>> GetByVersion(Guid versionId, CancellationToken ct)
    {
        var result = await _catalog.GetDimensionsAsync(versionId, ct);
        return Ok(ApiResponse<List<HeiDimensionDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<HeiDimensionDto>>> Create([FromBody] CreateHeiDimensionRequest request, CancellationToken ct)
    {
        var result = await _catalog.CreateDimensionAsync(request, UserId, ct);
        return Ok(ApiResponse<HeiDimensionDto>.Ok(result));
    }
}
