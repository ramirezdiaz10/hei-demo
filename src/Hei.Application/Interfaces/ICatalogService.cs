// src/Hei.Application/Interfaces/ICatalogService.cs
using Hei.Application.DTOs.Catalog;

namespace Hei.Application.Interfaces;

public interface ICatalogService
{
    // Modelos
    Task<List<HeiModelDto>> GetModelsAsync(CancellationToken ct = default);
    Task<HeiModelDto> GetModelByIdAsync(Guid id, CancellationToken ct = default);
    Task<HeiModelDto> CreateModelAsync(CreateHeiModelRequest request, string userId, CancellationToken ct = default);

    // Versiones
    Task<List<HeiModelVersionDto>> GetVersionsAsync(Guid modelId, CancellationToken ct = default);
    Task<HeiModelVersionDto> GetVersionByIdAsync(Guid id, CancellationToken ct = default);
    Task<HeiModelVersionDto> CreateVersionAsync(CreateHeiModelVersionRequest request, string userId, CancellationToken ct = default);
    Task<HeiModelVersionDto> PublishVersionAsync(Guid id, string userId, CancellationToken ct = default);

    // Dimensiones
    Task<List<HeiDimensionDto>> GetDimensionsAsync(Guid versionId, CancellationToken ct = default);
    Task<HeiDimensionDto> CreateDimensionAsync(CreateHeiDimensionRequest request, string userId, CancellationToken ct = default);

    // Criterios
    Task<List<HeiCriterionDto>> GetCriteriaAsync(Guid dimensionId, CancellationToken ct = default);
    Task<HeiCriterionDto> CreateCriterionAsync(CreateHeiCriterionRequest request, string userId, CancellationToken ct = default);
}
