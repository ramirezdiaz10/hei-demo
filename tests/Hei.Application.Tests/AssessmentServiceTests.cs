// tests/Hei.Application.Tests/AssessmentServiceTests.cs
using FluentAssertions;
using Hei.Application.DTOs.Assessments;
using Hei.Application.Interfaces;
using Hei.Application.Services;
using Hei.Domain.Entities;
using Hei.Domain.Enums;
using Hei.Domain.Exceptions;
using Hei.Domain.Interfaces;
using Moq;
using Xunit;

namespace Hei.Application.Tests;

public class AssessmentServiceTests
{
    private readonly Mock<IRepository<Assessment>> _assessmentRepo = new();
    private readonly Mock<IRepository<AssessmentResponse>> _responseRepo = new();
    private readonly Mock<IRepository<HeiModelVersion>> _versionRepo = new();
    private readonly Mock<IRepository<HeiCriterion>> _criterionRepo = new();
    private readonly Mock<IRepository<HeiDimension>> _dimensionRepo = new();
    private readonly Mock<IRepository<Solution>> _solutionRepo = new();
    private readonly Mock<IRepository<EvidenceItem>> _evidenceRepo = new();
    private readonly Mock<IRepository<AssessmentScore>> _scoreRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IAuditService> _audit = new();

    private AssessmentService CreateService() => new(
        _assessmentRepo.Object, _responseRepo.Object, _versionRepo.Object,
        _criterionRepo.Object, _dimensionRepo.Object, _solutionRepo.Object,
        _evidenceRepo.Object, _scoreRepo.Object, _uow.Object, _audit.Object);

    [Fact]
    public async Task Create_WithPublishedVersion_Succeeds()
    {
        var versionId = Guid.NewGuid();
        var solutionId = Guid.NewGuid();

        _versionRepo.Setup(r => r.GetByIdAsync(versionId, default))
            .ReturnsAsync(new HeiModelVersion { Id = versionId, Status = ModelVersionStatus.Published });
        _solutionRepo.Setup(r => r.GetByIdAsync(solutionId, default))
            .ReturnsAsync(new Solution { Id = solutionId, Name = "Test" });
        _assessmentRepo.Setup(r => r.AddAsync(It.IsAny<Assessment>(), default))
            .ReturnsAsync((Assessment a, CancellationToken _) => a);
        _responseRepo.Setup(r => r.CountAsync(It.IsAny<System.Linq.Expressions.Expression<Func<AssessmentResponse, bool>>>(), default))
            .ReturnsAsync(0);
        _dimensionRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<HeiDimension, bool>>>(), default))
            .ReturnsAsync(new List<HeiDimension>());

        var service = CreateService();
        var result = await service.CreateAsync(new CreateAssessmentRequest
        {
            SolutionId = solutionId, HeiModelVersionId = versionId, Title = "Test eval"
        }, "user1");

        result.Should().NotBeNull();
        result.Title.Should().Be("Test eval");
        result.Status.Should().Be("Draft");
    }

    [Fact]
    public async Task Create_WithDraftVersion_ThrowsBusinessRule()
    {
        var versionId = Guid.NewGuid();
        _versionRepo.Setup(r => r.GetByIdAsync(versionId, default))
            .ReturnsAsync(new HeiModelVersion { Id = versionId, Status = ModelVersionStatus.Draft });

        var service = CreateService();
        var act = () => service.CreateAsync(new CreateAssessmentRequest
        {
            HeiModelVersionId = versionId, SolutionId = Guid.NewGuid(), Title = "Test"
        }, "user1");

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*publicada*");
    }

    [Fact]
    public async Task AssignReviewer_SameAsEvaluator_Throws()
    {
        var id = Guid.NewGuid();
        _assessmentRepo.Setup(r => r.GetByIdAsync(id, default))
            .ReturnsAsync(new Assessment { Id = id, EvaluatorId = "user1" });

        var service = CreateService();
        var act = () => service.AssignReviewerAsync(id, new AssignReviewerRequest { ReviewerId = "user1" }, "admin");

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*distinto*");
    }

    [Fact]
    public async Task Start_OnlyFromDraft()
    {
        var id = Guid.NewGuid();
        _assessmentRepo.Setup(r => r.GetByIdAsync(id, default))
            .ReturnsAsync(new Assessment { Id = id, Status = AssessmentStatus.InProgress });

        var service = CreateService();
        var act = () => service.StartAsync(id, "user1");

        await act.Should().ThrowAsync<BusinessRuleException>();
    }
}
