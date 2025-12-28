namespace Identity.UnitTests.Infrastructure.Authorization;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Domain.Authorization;
using Identity.Domain.Authorization.Matrix;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.Infrastructure.Authorization;
using Identity.Infrastructure.Persistence;
using Common;
using Common.TestDataBuilders;
using Microsoft.EntityFrameworkCore;
using Moq;
using Serilog;
using Xunit;

// Note: PermissionSimulator использует DbContext для получения разрешений из ролей
// Для полного unit тестирования SimulateByRoleIdsAsync нужен более сложный mock DbContext
// или использование InMemory database. Здесь оставлены только базовые проверки валидации.

/// <summary>
/// Unit тесты для PermissionSimulator.
/// </summary>
public sealed class PermissionSimulatorTests
{
    private readonly Mock<IPermissionMatrix> _permissionMatrixMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRoleRepository> _roleRepositoryMock;
    private readonly Mock<ApplicationDbContext> _dbContextMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly PermissionSimulator _simulator;

    public PermissionSimulatorTests()
    {
        _permissionMatrixMock = new Mock<IPermissionMatrix>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _dbContextMock = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
        _loggerMock = new Mock<ILogger>();

        _simulator = new PermissionSimulator(
            _permissionMatrixMock.Object,
            _userRepositoryMock.Object,
            _roleRepositoryMock.Object,
            _dbContextMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task SimulateByUserIdAsync_WhenUserExists_ShouldReturnSimulationResult()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action", "Resource2.Action2"];
        string[] userPermissions = ["Resource.Action", "Resource3.Action3"];

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId)
            .WithEmail(TestConstants.TestEmail)
            .Build();

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(userId, tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userPermissions);

        // Act
        SimulationResult result = await _simulator.SimulateByUserIdAsync(userId, tenantId, permissions, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.HasPermission.Should().ContainKey("Resource.Action");
        result.HasPermission["Resource.Action"].Should().BeTrue();
        result.HasPermission.Should().ContainKey("Resource2.Action2");
        result.HasPermission["Resource2.Action2"].Should().BeFalse();
        result.AllUserPermissions.Should().BeEquivalentTo(userPermissions);
        result.Explanations.Should().ContainKey("Resource.Action");
        result.Explanations.Should().ContainKey("Resource2.Action2");
    }

    [Fact]
    public async Task SimulateByUserIdAsync_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _simulator.SimulateByUserIdAsync(userId, tenantId, permissions, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with id '{userId}' not found.");
    }

    [Fact]
    public async Task SimulateByUserIdAsync_WhenUserBelongsToDifferentTenant_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var differentTenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(differentTenantId)
            .Build();

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        Func<Task> act = async () => await _simulator.SimulateByUserIdAsync(userId, tenantId, permissions, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User '{userId}' does not belong to tenant '{tenantId}'.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SimulateByUserIdAsync_WhenInvalidPermission_ShouldStillProcess(string? invalidPermission)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        IEnumerable<string> permissions = new[] { "Resource.Action", invalidPermission! }.Where(p => p != null);
        string[] userPermissions = ["Resource.Action"];

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId)
            .Build();

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _permissionMatrixMock.Setup(x => x.GetUserPermissionsAsync(userId, tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userPermissions);

        // Act
        SimulationResult result = await _simulator.SimulateByUserIdAsync(userId, tenantId, permissions, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.HasPermission.Should().ContainKey("Resource.Action");
    }

    // Note: Тест для SimulateByRoleIdsAsync требует сложной настройки DbContext mock
    // или использования InMemory database. Для unit тестов это лучше вынести в интеграционные тесты.
    // Здесь оставляем только базовые проверки валидации.

    [Fact]
    public async Task SimulateByRoleIdsAsync_WhenNoRolesProvided_ShouldThrowArgumentException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];
        Guid[] emptyRoleIds = [];

        // Act
        Func<Task> act = async () => await _simulator.SimulateByRoleIdsAsync(emptyRoleIds, tenantId, permissions, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("At least one role ID must be provided.*");
    }

    [Fact]
    public async Task SimulateByRoleIdsAsync_WhenRoleNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        Func<Task> act = async () => await _simulator.SimulateByRoleIdsAsync([roleId], tenantId, permissions, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with id '{roleId}' not found.");
    }

    [Fact]
    public async Task SimulateByRoleIdsAsync_WhenRoleBelongsToDifferentTenant_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var differentTenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];

        Role role = new RoleBuilder()
            .WithId(roleId)
            .WithTenantId(differentTenantId)
            .WithName("Role")
            .Build();

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        // Note: Этот тест требует настройки DbContext mock для получения разрешений
        // Для упрощения проверяем только валидацию tenant
        // Act
        Func<Task> act = async () => await _simulator.SimulateByRoleIdsAsync([roleId], tenantId, permissions, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role '{roleId}' does not belong to tenant '{tenantId}'.");
    }

    [Fact]
    public async Task SimulateByUserIdAsync_WhenInvalidUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        string[] permissions = ["Resource.Action"];

        // Act - используем Guid.Empty, что является невалидным значением
        Func<Task> act = async () => await _simulator.SimulateByUserIdAsync(
            Guid.Empty,
            tenantId,
            permissions,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }
}
