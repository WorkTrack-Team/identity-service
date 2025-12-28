using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.AssignRole;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Users.Commands.AssignRole;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для AssignRoleToUserCommandHandler.
/// </summary>
public sealed class AssignRoleToUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRoleRepository> _roleRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly AssignRoleToUserCommandHandler _handler;

    public AssignRoleToUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();
        _eventPublisherMock = new Mock<IIntegrationEventPublisher>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _eventPublisherMock.Setup(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new AssignRoleToUserCommandHandler(
            _userRepositoryMock.Object,
            _roleRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object,
            _eventPublisherMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldAssignRoleToUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new AssignRoleToUserCommand(userId, roleId);

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId)
            .WithEmail(TestConstants.TestEmail)
            .WithFirstName(TestConstants.TestFirstName)
            .WithLastName(TestConstants.TestLastName)
            .Build();

        var role = new Role(
            roleId,
            tenantId,
            "Admin",
            "Administrator role",
            false,
            _dateTimeProviderMock.Object);

        var userDto = new UserDto(
            userId,
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            true,
            [roleId],
            DateTime.UtcNow,
            null,
            null,
            null);

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<UserDto>(user))
            .Returns(userDto);

        // Act
        UserDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        user.RoleIds.Should().Contain(roleId);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(
            x => x.PublishAsync(
                It.Is<IIntegrationEvent>(e => e.GetType().Name == "UserRoleAssignedIntegrationEvent"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.role.assigned");
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new AssignRoleToUserCommand(userId, roleId);

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with id '{userId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "user.assignrole",
                It.Is<object>(o => o.ToString()!.Contains("user_not_found"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRoleNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new AssignRoleToUserCommand(userId, roleId);

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId)
            .WithEmail(TestConstants.TestEmail)
            .Build();

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with id '{roleId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "user.assignrole", "role_not_found");
    }

    [Fact]
    public async Task Handle_WhenTenantMismatch_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId1 = Guid.NewGuid();
        var tenantId2 = Guid.NewGuid();
        var command = new AssignRoleToUserCommand(userId, roleId);

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId1)
            .WithEmail(TestConstants.TestEmail)
            .Build();

        var role = new Role(
            roleId,
            tenantId2, // Different tenant
            "Admin",
            "Administrator role",
            false,
            _dateTimeProviderMock.Object);

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Role and user must belong to the same tenant.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "user.assignrole", "tenant_mismatch");
    }

    [Fact]
    public async Task Handle_WhenCancellationTokenCancelled_ShouldPropagateCancellation()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new AssignRoleToUserCommand(userId, roleId);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        // Act
        Func<Task> act = async () => await _handler.Handle(command, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
