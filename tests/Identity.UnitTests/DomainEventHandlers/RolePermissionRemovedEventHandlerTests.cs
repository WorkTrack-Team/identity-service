using Identity.Application.DomainEventHandlers;
using Identity.Domain.Authorization.Matrix;
using Identity.Domain.DomainEvents;

namespace Identity.UnitTests.DomainEventHandlers;

using System;
using System.Threading;
using System.Threading.Tasks;

using Moq;
using Serilog;
using Xunit;

/// <summary>
/// Unit тесты для RolePermissionRemovedEventHandler.
/// </summary>
public sealed class RolePermissionRemovedEventHandlerTests
{
    private readonly Mock<IPermissionMatrix> _permissionMatrixMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly RolePermissionRemovedEventHandler _handler;

    public RolePermissionRemovedEventHandlerTests()
    {
        _permissionMatrixMock = new Mock<IPermissionMatrix>();
        _loggerMock = new Mock<ILogger>();

        _handler = new RolePermissionRemovedEventHandler(
            _permissionMatrixMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidEvent_ShouldInvalidateRolePermissions()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var notification = new RolePermissionRemovedEvent(roleId, tenantId, permissionId);

        // Act
        await _handler.Handle(notification, CancellationToken.None);

        // Assert
        _permissionMatrixMock.Verify(
            x => x.InvalidateRolePermissionsAsync(roleId, tenantId, It.IsAny<CancellationToken>()),
            Times.Once);

        _loggerMock.Verify(
            x => x.Debug(
                "Invalidated permission cache for users with role {RoleId} after permission {PermissionId} removal",
                roleId,
                permissionId),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenExceptionThrown_ShouldLogError()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var notification = new RolePermissionRemovedEvent(roleId, tenantId, permissionId);

        var exception = new InvalidOperationException("Test error");

        _permissionMatrixMock.Setup(x => x.InvalidateRolePermissionsAsync(
                roleId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act
        await _handler.Handle(notification, CancellationToken.None);

        // Assert
        _loggerMock.Verify(
            x => x.Error(
                It.Is<Exception>(e => e == exception),
                "Failed to invalidate permission cache for role {RoleId} after permission removal",
                roleId),
            Times.Once);
    }
}
