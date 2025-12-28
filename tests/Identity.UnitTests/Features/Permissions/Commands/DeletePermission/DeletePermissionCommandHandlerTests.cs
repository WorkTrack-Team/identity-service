using Identity.Application.Features.Permissions.Commands.DeletePermission;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Permissions.Commands.DeletePermission;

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
/// Unit тесты для DeletePermissionCommandHandler.
/// </summary>
public sealed class DeletePermissionCommandHandlerTests
{
    private readonly Mock<IPermissionRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly DeletePermissionCommandHandler _handler;

    public DeletePermissionCommandHandlerTests()
    {
        _repositoryMock = new Mock<IPermissionRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new DeletePermissionCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPermissionNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var command = new DeletePermissionCommand(permissionId);

        _repositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Permission?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Permission with id '{permissionId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "permission.delete",
                It.Is<object>(o => o.ToString()!.Contains("not_found"))),
            Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldDeletePermission()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new DeletePermissionCommand(permissionId);

        var permission = new Permission(
            permissionId,
            tenantId,
            "User",
            "Read",
            null,
            "Read users",
            _dateTimeProviderMock.Object);

        _repositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permission);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        permission.IsDeleted.Should().BeTrue();
        permission.DeletedAt.Should().NotBeNull();

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.deleted");
    }
}
