// tests/Hei.Application.Tests/CatalogServiceTests.cs
using FluentAssertions;
using Hei.Application.DTOs.Catalog;
using Hei.Application.Interfaces;
using Hei.Application.Services;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;
using Moq;
using Xunit;

namespace Hei.Application.Tests;

public class CatalogServiceTests
{
    private readonly Mock<IRepository<HeiModel>> _modelRepo = new();
    private readonly Mock<IRepository<HeiModelVersion>> _versionRepo = new();
    private readonly Mock<IRepository<HeiDimension>> _dimensionRepo = new();
    private readonly Mock<IRepository<HeiCriterion>> _criterionRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IAuditService> _audit = new();

    private CatalogService CreateService() => new(
        _modelRepo.Object, _versionRepo.Object, _dimensionRepo.Object,
        _criterionRepo.Object, _uow.Object, _audit.Object);

    [Fact]
    public async Task PublishVersion_FromDraft_Succeeds()
    {
        var versionId = Guid.NewGuid();
        _versionRepo.Setup(r => r.GetByIdAsync(versionId, default))
            .ReturnsAsync(new HeiModelVersion { Id = versionId, Status = ModelVersionStatus.Draft, HeiModelId = Guid.NewGuid() });
        _dimensionRepo.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<HeiDimension, bool>>>(), default))
            .ReturnsAsync(3);

        var service = CreateService();
        var result = await service.PublishVersionAsync(versionId, "admin");

        result.Status.Should().Be("Published");
        result.PublishedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task PublishVersion_AlreadyPublished_Throws()
    {
        var versionId = Guid.NewGuid();
        _versionRepo.Setup(r => r.GetByIdAsync(versionId, default))
            .ReturnsAsync(new HeiModelVersion { Id = versionId, Status = ModelVersionStatus.Published });

        var service = CreateService();
        var act = () => service.PublishVersionAsync(versionId, "admin");

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Draft*");
    }

    [Fact]
    public async Task PublishVersion_NoDimensions_Throws()
    {
        var versionId = Guid.NewGuid();
        _versionRepo.Setup(r => r.GetByIdAsync(versionId, default))
            .ReturnsAsync(new HeiModelVersion { Id = versionId, Status = ModelVersionStatus.Draft });
        _dimensionRepo.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<HeiDimension, bool>>>(), default))
            .ReturnsAsync(0);

        var service = CreateService();
        var act = () => service.PublishVersionAsync(versionId, "admin");

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*dimensión*");
    }
}
