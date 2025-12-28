using Identity.Domain.Authorization.Matrix;
using Identity.Infrastructure.Authorization;

namespace Identity.UnitTests.Infrastructure.Authorization;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Serilog;
using Xunit;

/// <summary>
/// Unit тесты для AuthorizationEngine.
/// </summary>
public sealed class AuthorizationEngineTests
{
    private readonly Mock<IPermissionMatrix> _permissionMatrixMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly AuthorizationEngine _engine;

    public AuthorizationEngineTests()
    {
        _permissionMatrixMock = new Mock<IPermissionMatrix>();
        _loggerMock = new Mock<ILogger>();

        _engine = new AuthorizationEngine(
            _permissionMatrixMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task HasPermissionAsync_WhenUserHasPermission_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write", "Role.Read" };

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasPermissionAsync(userId, tenantId, "User.Read", CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        _loggerMock.Verify(
            x => x.Debug(
                "Permission check for user {UserId} in tenant {TenantId}: permission '{Permission}' = {Result}",
                userId,
                tenantId,
                "User.Read",
                true),
            Times.Once);
    }

    [Fact]
    public async Task HasPermissionAsync_WhenUserDoesNotHavePermission_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write" };

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasPermissionAsync(userId, tenantId, "Role.Delete", CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task HasPermissionAsync_WhenPermissionCaseInsensitive_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write" };

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasPermissionAsync(userId, tenantId, "user.read", CancellationToken.None);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task HasAnyPermissionAsync_WhenUserHasAtLeastOne_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write" };
        string[] requestedPermissions = ["User.Read", "Role.Delete", "Permission.Create"];

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasAnyPermissionAsync(userId, tenantId, requestedPermissions, CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        _loggerMock.Verify(
            x => x.Debug(
                "Any permission check for user {UserId} in tenant {TenantId}: {Count} permissions, result = {Result}",
                userId,
                tenantId,
                3,
                true),
            Times.Once);
    }

    [Fact]
    public async Task HasAnyPermissionAsync_WhenUserHasNone_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write" };
        string[] requestedPermissions = ["Role.Delete", "Permission.Create"];

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasAnyPermissionAsync(userId, tenantId, requestedPermissions, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task HasAnyPermissionAsync_WhenEmptyPermissions_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        // Act
        bool result = await _engine.HasAnyPermissionAsync(userId, tenantId, [], CancellationToken.None);

        // Assert
        result.Should().BeFalse();
        _permissionMatrixMock.Verify(
            x => x.GetUserPermissionsAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HasAllPermissionsAsync_WhenUserHasAll_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write", "Role.Read" };
        string[] requestedPermissions = ["User.Read", "User.Write"];

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasAllPermissionsAsync(userId, tenantId, requestedPermissions, CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        _loggerMock.Verify(
            x => x.Debug(
                "All permissions check for user {UserId} in tenant {TenantId}: {Count} permissions, result = {Result}",
                userId,
                tenantId,
                2,
                true),
            Times.Once);
    }

    [Fact]
    public async Task HasAllPermissionsAsync_WhenUserMissingOne_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write" };
        string[] requestedPermissions = ["User.Read", "User.Write", "Role.Delete"];

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        bool result = await _engine.HasAllPermissionsAsync(userId, tenantId, requestedPermissions, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task HasAllPermissionsAsync_WhenEmptyPermissions_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        // Act
        bool result = await _engine.HasAllPermissionsAsync(userId, tenantId, [], CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        _permissionMatrixMock.Verify(
            x => x.GetUserPermissionsAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetUserPermissionsAsync_ShouldReturnPermissionsFromMatrix()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var permissions = new List<string> { "User.Read", "User.Write", "Role.Read" };

        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        IReadOnlyCollection<string> result = await _engine.GetUserPermissionsAsync(userId, tenantId, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(3);
        result.Should().Contain("User.Read");
        result.Should().Contain("User.Write");
        result.Should().Contain("Role.Read");
    }
}
