using Identity.Application.DTOs;
using Identity.Application.Features.Tenants.Commands.UpdateTenant;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Tenants.Commands.UpdateTenant;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для UpdateTenantCommandHandler.
/// </summary>
public sealed class UpdateTenantCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly UpdateTenantCommandHandler _handler;

    public UpdateTenantCommandHandlerTests()
    {
        _repositoryMock = new Mock<ITenantRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new UpdateTenantCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldUpdateTenant()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new UpdateTenantCommand(tenantId, "Updated Tenant Name");

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        var tenantDto = new TenantDto(
            tenantId,
            "Updated Tenant Name",
            TestConstants.TestTenantSlug,
            true,
            DateTime.UtcNow,
            DateTime.UtcNow,
            null,
            null);

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mapperMock.Setup(x => x.Map<TenantDto>(tenant))
            .Returns(tenantDto);

        // Act
        TenantDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Updated Tenant Name");

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _metricsMock.Verify(
            x => x.IncrementCounter(
                "tenant.updated",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenTenantNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new UpdateTenantCommand(tenantId, "Updated Name");

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with id '{tenantId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "tenant.update", "not_found");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenEmptyName_ShouldNotUpdateName()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new UpdateTenantCommand(tenantId, "   ");

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        TenantDto tenantDto = TenantDtoMother.Create(tenantId, TestConstants.TestTenantName, TestConstants.TestTenantSlug);

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mapperMock.Setup(x => x.Map<TenantDto>(tenant))
            .Returns(tenantDto);

        // Act
        TenantDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Name.Should().Be(TestConstants.TestTenantName);
    }
}
