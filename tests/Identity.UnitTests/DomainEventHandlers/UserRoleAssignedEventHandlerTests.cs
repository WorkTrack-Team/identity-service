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
/// Unit тесты для UserRoleAssignedEventHandler.
/// </summary>
public sealed class UserRoleAssignedEventHandlerTests
{
    private readonly Mock<IPermissionMatrix> _permissionMatrixMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly UserRoleAssignedEventHandler _handler;

    public UserRoleAssignedEventHandlerTests()
    {
        _permissionMatrixMock = new Mock<IPermissionMatrix>();
        _loggerMock = new Mock<ILogger>();

        _handler = new UserRoleAssignedEventHandler(
            _permissionMatrixMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidEvent_ShouldInvalidateUserPermissions()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var notification = new UserRoleAssignedEvent(userId, tenantId, roleId);

        // Act
        await _handler.Handle(notification, CancellationToken.None);

        // Assert
        _permissionMatrixMock.Verify(
            x => x.InvalidateUserPermissionsAsync(userId, tenantId, It.IsAny<CancellationToken>()),
            Times.Once);

        _loggerMock.Verify(
            x => x.Debug(
                "Invalidated permission cache for user {UserId} after role {RoleId} assignment",
                userId,
                roleId),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenExceptionThrown_ShouldLogError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var notification = new UserRoleAssignedEvent(userId, tenantId, roleId);

        var exception = new InvalidOperationException("Test error");

        _permissionMatrixMock.Setup(x => x.InvalidateUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act
        await _handler.Handle(notification, CancellationToken.None);

        // Assert
        _loggerMock.Verify(
            x => x.Error(
                It.Is<Exception>(e => e == exception),
                "Failed to invalidate permission cache for user {UserId} after role assignment",
                userId),
            Times.Once);
    }
}
