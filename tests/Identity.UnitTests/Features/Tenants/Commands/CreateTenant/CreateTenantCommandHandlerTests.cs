using Identity.Application.DTOs;
using Identity.Application.Features.Tenants.Commands.CreateTenant;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.Infrastructure.Persistence;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Tenants.Commands.CreateTenant;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для CreateTenantCommandHandler.
/// </summary>
public sealed class CreateTenantCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly ApplicationDbContext _dbContext;
    private readonly CreateTenantCommandHandler _handler;

    public CreateTenantCommandHandlerTests()
    {
        _repositoryMock = new Mock<ITenantRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();
        _eventPublisherMock = new Mock<IIntegrationEventPublisher>();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _dbContext = new ApplicationDbContext(options);

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _eventPublisherMock.Setup(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new CreateTenantCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object,
            _dbContext,
            _eventPublisherMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCreateTenant()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateTenantCommand(
            TestConstants.TestTenantName,
            TestConstants.TestTenantSlug);

        TenantDto tenantDto = TenantDtoMother.Create(tenantId, TestConstants.TestTenantName, TestConstants.TestTenantSlug);

        _repositoryMock.Setup(x => x.ExistsBySlugAsync(TestConstants.TestTenantSlug, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<TenantDto>(It.IsAny<Tenant>()))
            .Returns(tenantDto);

        // Act
        TenantDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(TestConstants.TestTenantName);
        result.Slug.Should().Be(TestConstants.TestTenantSlug);

        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Tenant>(), It.IsAny<CancellationToken>()), Times.Once);
        // Note: dbContext.SaveChangesAsync is called directly in the handler, not through unitOfWork
        // Since we're using mocks, we don't verify database state here (that's for integration tests)
        _eventPublisherMock.Verify(
            x => x.PublishAsync(
                It.Is<IIntegrationEvent>(e => e.GetType().Name == "TenantCreatedIntegrationEvent"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _metricsMock.Verify(
            x => x.IncrementCounter(
                "tenant.created",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenSlugExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var command = new CreateTenantCommand(
            TestConstants.TestTenantName,
            TestConstants.TestTenantSlug);

        _repositoryMock.Setup(x => x.ExistsBySlugAsync(TestConstants.TestTenantSlug, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with slug '{TestConstants.TestTenantSlug}' already exists.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "tenant.create", "slug_exists");
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Tenant>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WhenInvalidName_ShouldThrowArgumentException(string? name)
    {
        // Arrange
        var command = new CreateTenantCommand(name!, TestConstants.TestTenantSlug);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WhenInvalidSlug_ShouldThrowArgumentException(string? slug)
    {
        // Arrange
        var command = new CreateTenantCommand(TestConstants.TestTenantName, slug!);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }
}
