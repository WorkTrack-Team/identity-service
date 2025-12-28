using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Commands.RemovePermission;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Roles.Commands.RemovePermission;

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
/// Unit тесты для RemovePermissionFromRoleCommandHandler.
/// </summary>
public sealed class RemovePermissionFromRoleCommandHandlerTests
{
    private readonly Mock<IRoleRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly RemovePermissionFromRoleCommandHandler _handler;

    public RemovePermissionFromRoleCommandHandlerTests()
    {
        _repositoryMock = new Mock<IRoleRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new RemovePermissionFromRoleCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldRemovePermissionFromRole()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new RemovePermissionFromRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        // Add permission first
        role.AddPermission(permissionId, _dateTimeProviderMock.Object);

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, "TestRole", "Test description", false);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        role.PermissionIds.Should().NotContain(permissionId);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _metricsMock.Verify(
            x => x.IncrementCounter(
                "role.permission.removed",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRoleNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var command = new RemovePermissionFromRoleCommand(roleId, permissionId);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with id '{roleId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "role.removepermission", "role_not_found");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPermissionNotInRole_ShouldNotThrow()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new RemovePermissionFromRoleCommand(roleId, permissionId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            _dateTimeProviderMock.Object);

        // Permission is not added to role

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, "TestRole", "Test description", false);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        role.PermissionIds.Should().NotContain(permissionId);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
