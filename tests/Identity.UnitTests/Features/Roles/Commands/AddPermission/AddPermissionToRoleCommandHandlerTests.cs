using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Commands.AddPermission;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Roles.Commands.AddPermission;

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
/// Unit тесты для AddPermissionToRoleCommandHandler.
/// </summary>
public sealed class AddPermissionToRoleCommandHandlerTests
{
    private readonly Mock<IRoleRepository> _roleRepositoryMock;
    private readonly Mock<IPermissionRepository> _permissionRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly AddPermissionToRoleCommandHandler _handler;

    public AddPermissionToRoleCommandHandlerTests()
    {
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _permissionRepositoryMock = new Mock<IPermissionRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new AddPermissionToRoleCommandHandler(
            _roleRepositoryMock.Object,
            _permissionRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldAddPermissionToRole()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new AddPermissionToRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        var permission = new Permission(
            permissionId,
            tenantId,
            "User",
            "Read",
            null,
            "Read users",
            _dateTimeProviderMock.Object);

        RoleDto roleDto = RoleDtoMother.CreateFull(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            [permissionId]);

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _permissionRepositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permission);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        role.PermissionIds.Should().Contain(permissionId);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "role.permission.added");
    }

    [Fact]
    public async Task Handle_WhenRoleNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var command = new AddPermissionToRoleCommand(roleId, permissionId);

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with id '{roleId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "role.addpermission",
                It.Is<object>(o => o.ToString()!.Contains("role_not_found"))),
            Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPermissionNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new AddPermissionToRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _permissionRepositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Permission?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Permission with id '{permissionId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "role.addpermission", "permission_not_found");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenTenantMismatch_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId1 = Guid.NewGuid();
        var tenantId2 = Guid.NewGuid();
        var command = new AddPermissionToRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId1,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        var permission = new Permission(
            permissionId,
            tenantId2, // Different tenant
            "User",
            "Read",
            null,
            "Read users",
            _dateTimeProviderMock.Object);

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _permissionRepositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permission);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Permission and role must belong to the same tenant.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "role.addpermission", "tenant_mismatch");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPermissionAlreadyAdded_ShouldNotThrow()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new AddPermissionToRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        var permission = new Permission(
            permissionId,
            tenantId,
            "User",
            "Read",
            null,
            "Read users",
            _dateTimeProviderMock.Object);

        // Add permission first time
        role.AddPermission(permissionId, _dateTimeProviderMock.Object);

        RoleDto roleDto = RoleDtoMother.CreateFull(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            [permissionId]);

        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _permissionRepositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permission);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        role.PermissionIds.Should().Contain(permissionId);
        role.PermissionIds.Count.Should().Be(1); // Still only one permission

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
