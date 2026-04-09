// src/Hei.Api/Controllers/AuditController.cs
using Hei.Application.DTOs.Audit;
using Hei.Application.Interfaces;
using Hei.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hei.Api.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize(Roles = $"{HeiConstants.Roles.Admin},{HeiConstants.Roles.Auditor}")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _service;

    public AuditController(IAuditService service) => _service = service;

    [HttpGet("by-entity")]
    public async Task<ActionResult<ApiResponse<List<AuditLogDto>>>> GetByEntity([FromQuery] string entityType, [FromQuery] string entityId, CancellationToken ct)
    {
        var result = await _service.GetByEntityAsync(entityType, entityId, ct);
        return Ok(ApiResponse<List<AuditLogDto>>.Ok(result));
    }

    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<ApiResponse<List<AuditLogDto>>>> GetByUser(string userId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var result = await _service.GetByUserAsync(userId, from, to, ct);
        return Ok(ApiResponse<List<AuditLogDto>>.Ok(result));
    }
}
