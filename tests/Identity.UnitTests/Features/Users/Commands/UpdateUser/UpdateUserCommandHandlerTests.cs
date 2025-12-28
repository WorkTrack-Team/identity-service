namespace Identity.UnitTests.Features.Users.Commands.UpdateUser;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.UpdateUser;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Common.TestHelpers;
using Common.TestHelpers.ObjectMothers;
using MapsterMapper;
using Moq;
using Serilog;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Localization.Localization;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для UpdateUserCommandHandler.
/// </summary>
public sealed class UpdateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IUserSynchronizationService> _userSynchronizationServiceMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly Mock<ILocalizationProvider> _localizationProviderMock;
    private readonly UpdateUserCommandHandler _handler;

    public UpdateUserCommandHandlerTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();
        _userSynchronizationServiceMock = new Mock<IUserSynchronizationService>();
        _loggerMock = new Mock<ILogger>();
        _localizationProviderMock = new Mock<ILocalizationProvider>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new UpdateUserCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object,
            _userSynchronizationServiceMock.Object,
            _loggerMock.Object,
            _localizationProviderMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new UpdateUserCommand(userId, "new@example.com", "New", "Name");

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _localizationProviderMock.Setup(x => x.GetString("Errors.UserNotFound", userId))
            .Returns($"User with id '{userId}' not found.");

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with id '{userId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter("user.update", It.Is<object>(o => o.ToString()!.Contains("not_found"))), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldUpdateUser()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var user = new User(
            userId,
            tenantId,
            "old@example.com",
            "Old",
            "Name",
            null,
            _dateTimeProviderMock.Object);

        var command = new UpdateUserCommand(userId, "new@example.com", "New", "Name");

        UserDto updatedUserDto = UserDtoMother.Create(userId, tenantId, "new@example.com", "New", "Name");

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _userSynchronizationServiceMock.Setup(x => x.UpdateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _mapperMock.Setup(x => x.Map<UserDto>(It.IsAny<User>()))
            .Returns(updatedUserDto);

        // Act
        UserDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(updatedUserDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _userSynchronizationServiceMock.Verify(x => x.UpdateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.updated");
    }
}
