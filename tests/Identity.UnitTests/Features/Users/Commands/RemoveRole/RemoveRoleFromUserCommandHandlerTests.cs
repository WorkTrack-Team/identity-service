using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.RemoveRole;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Users.Commands.RemoveRole;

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
/// Unit тесты для RemoveRoleFromUserCommandHandler.
/// </summary>
public sealed class RemoveRoleFromUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRoleRepository> _roleRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly RemoveRoleFromUserCommandHandler _handler;

    public RemoveRoleFromUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new RemoveRoleFromUserCommandHandler(
            _userRepositoryMock.Object,
            _roleRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldRemoveRoleFromUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new RemoveRoleFromUserCommand(userId, roleId);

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

        // Assign role first
        user.AssignRole(roleId, _dateTimeProviderMock.Object);

        var userDto = new UserDto(
            userId,
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            true,
            [],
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
        user.RoleIds.Should().NotContain(roleId);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.role.removed");
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new RemoveRoleFromUserCommand(userId, roleId);

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with id '{userId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "user.removerole",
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
        var command = new RemoveRoleFromUserCommand(userId, roleId);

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

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "user.removerole", "role_not_found");
    }

    [Fact]
    public async Task Handle_WhenCancellationTokenCancelled_ShouldPropagateCancellation()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new RemoveRoleFromUserCommand(userId, roleId);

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
