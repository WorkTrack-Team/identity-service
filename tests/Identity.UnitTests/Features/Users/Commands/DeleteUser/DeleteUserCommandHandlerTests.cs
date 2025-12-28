using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Users.Commands.DeleteUser;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Features.Users.Commands.DeleteUser;

using Moq;

using WorkTrack.Data.UnitOfWork;
using WorkTrack.Localization.Localization;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для DeleteUserCommandHandler.
/// </summary>
public sealed class DeleteUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IUserSynchronizationService> _userSynchronizationServiceMock;
    private readonly Mock<ILocalizationProvider> _localizationProviderMock;
    private readonly DeleteUserCommandHandler _handler;

    public DeleteUserCommandHandlerTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _userSynchronizationServiceMock = new Mock<IUserSynchronizationService>();
        _localizationProviderMock = new Mock<ILocalizationProvider>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new DeleteUserCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _userSynchronizationServiceMock.Object,
            _localizationProviderMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new DeleteUserCommand(userId);

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _localizationProviderMock.Setup(x => x.GetString("Errors.UserNotFound", userId))
            .Returns($"User with id '{userId}' not found.");

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with id '{userId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "user.delete", "not_found");
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldDeleteUser()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var user = new User(
            userId,
            tenantId,
            "test@example.com",
            "Test",
            "User",
            "keycloak-user-id",
            _dateTimeProviderMock.Object);

        var command = new DeleteUserCommand(userId);

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _userSynchronizationServiceMock.Setup(x => x.DeleteUserAsync("keycloak-user-id", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userSynchronizationServiceMock.Verify(x => x.DeleteUserAsync("keycloak-user-id", It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.deleted");
    }
}
