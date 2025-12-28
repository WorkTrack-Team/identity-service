using Identity.Application.Features.Tenants.Commands.DeleteTenant;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Tenants.Commands.DeleteTenant;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для DeleteTenantCommandHandler.
/// </summary>
public sealed class DeleteTenantCommandHandlerTests
{
    private readonly Mock<ITenantRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly DeleteTenantCommandHandler _handler;

    public DeleteTenantCommandHandlerTests()
    {
        _repositoryMock = new Mock<ITenantRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new DeleteTenantCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTenantNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new DeleteTenantCommand(tenantId);

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with id '{tenantId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "tenant.delete",
                It.Is<object>(o => o.ToString()!.Contains("not_found"))),
            Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldDeleteTenant()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new DeleteTenantCommand(tenantId);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        tenant.IsDeleted.Should().BeTrue();
        tenant.DeletedAt.Should().NotBeNull();

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "tenant.deleted");
    }
}
