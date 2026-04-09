// src/Hei.Application/Interfaces/ISolutionService.cs
using Hei.Application.DTOs.Solutions;

namespace Hei.Application.Interfaces;

public interface ISolutionService
{
    Task<List<SolutionDto>> GetAllAsync(CancellationToken ct = default);
    Task<SolutionDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SolutionDto> CreateAsync(CreateSolutionRequest request, string userId, CancellationToken ct = default);
    Task<SolutionDto> UpdateAsync(Guid id, UpdateSolutionRequest request, string userId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken ct = default);
}
