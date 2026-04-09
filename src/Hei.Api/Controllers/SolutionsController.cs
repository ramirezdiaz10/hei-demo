// src/Hei.Api/Controllers/SolutionsController.cs
using Hei.Application.DTOs.Solutions;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/solutions")]
[Authorize]
public class SolutionsController : ControllerBase
{
    private readonly ISolutionService _service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    public SolutionsController(ISolutionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SolutionDto>>>> GetAll(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return Ok(ApiResponse<List<SolutionDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<SolutionDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<SolutionDto>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<SolutionDto>>> Create([FromBody] CreateSolutionRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, UserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<SolutionDto>.Ok(result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Evaluator}")]
    public async Task<ActionResult<ApiResponse<SolutionDto>>> Update(Guid id, [FromBody] UpdateSolutionRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, UserId, ct);
        return Ok(ApiResponse<SolutionDto>.Ok(result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = HeiConstants.Roles.Admin)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, UserId, ct);
        return Ok(ApiResponse.Ok("Solución eliminada."));
    }
}
