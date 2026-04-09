// src/Hei.Api/Controllers/HeiCriteriaController.cs
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/hei/criteria")]
[Authorize]
public class HeiCriteriaController : ControllerBase
{
    private readonly ICatalogService _catalog;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public HeiCriteriaController(ICatalogService catalog) => _catalog = catalog;

    [HttpGet("by-dimension/{dimensionId:guid}")]
    public async Task<ActionResult<ApiResponse<List<HeiCriterionDto>>>> GetByDimension(Guid dimensionId, CancellationToken ct)
    {
        var result = await _catalog.GetCriteriaAsync(dimensionId, ct);
        return Ok(ApiResponse<List<HeiCriterionDto>>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse<HeiCriterionDto>>> Create([FromBody] CreateHeiCriterionRequest request, CancellationToken ct)
    {
        var result = await _catalog.CreateCriterionAsync(request, UserId, ct);
        return Ok(ApiResponse<HeiCriterionDto>.Ok(result));
    }
}
