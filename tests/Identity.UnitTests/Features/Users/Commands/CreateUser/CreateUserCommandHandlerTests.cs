using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.CreateUser;
using Identity.Domain.Entities;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Users.Commands.CreateUser;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.Localization.Localization;
using Xunit;

/// <summary>
/// Unit тесты для CreateUserCommandHandler.
/// </summary>
public sealed class CreateUserCommandHandlerTests
{
    private readonly Mock<IUserCreationOrchestrator> _orchestratorMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILocalizationProvider> _localizationProviderMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _orchestratorMock = new Mock<IUserCreationOrchestrator>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _localizationProviderMock = new Mock<ILocalizationProvider>();
        _eventPublisherMock = new Mock<IIntegrationEventPublisher>();

        _eventPublisherMock.Setup(x => x.PublishAsync(It.IsAny<IIntegrationEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new CreateUserCommandHandler(
            _orchestratorMock.Object,
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _localizationProviderMock.Object,
            _eventPublisherMock.Object);
    }

    [Fact]
    public async Task Handle_WhenOrchestratorThrows_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateUserCommand(
            tenantId,
            "test@example.com",
            "John",
            "Doe");

        _orchestratorMock
            .Setup(x => x.CreateUserAsync(tenantId, "test@example.com", "John", "Doe", null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException($"Tenant with id '{tenantId}' not found."));

        _localizationProviderMock.Setup(x => x.GetString("Errors.TenantNotFound", tenantId))
            .Returns($"Tenant with id '{tenantId}' not found.");

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with id '{tenantId}' not found.");
    }

    [Fact]
    public async Task Handle_WhenEmailExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateUserCommand(
            tenantId,
            "test@example.com",
            "John",
            "Doe");

        _orchestratorMock
            .Setup(x => x.CreateUserAsync(tenantId, "test@example.com", "John", "Doe", null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException($"User with email 'test@example.com' already exists in tenant '{tenantId}'."));

        _localizationProviderMock.Setup(x => x.GetString("Errors.UserEmailExists", "test@example.com", tenantId))
            .Returns($"User with email 'test@example.com' already exists in tenant '{tenantId}'.");

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"User with email 'test@example.com' already exists in tenant '{tenantId}'.");
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCreateUser()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var command = new CreateUserCommand(
            tenantId,
            "test@example.com",
            "John",
            "Doe");

        var createdUser = new User(
            userId,
            tenantId,
            "test@example.com",
            "John",
            "Doe",
            null,
            null);

        UserDto userDto = UserDtoMother.Create(userId, tenantId, "test@example.com", "John", "Doe");

        _orchestratorMock
            .Setup(x => x.CreateUserAsync(tenantId, "test@example.com", "John", "Doe", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdUser);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _mapperMock.Setup(x => x.Map<UserDto>(createdUser))
            .Returns(userDto);

        // Act
        UserDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(userDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        _orchestratorMock.Verify(x => x.CreateUserAsync(tenantId, "test@example.com", "John", "Doe", null, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(
            x => x.PublishAsync(
                It.Is<IIntegrationEvent>(e => e.GetType().Name == "UserCreatedIntegrationEvent"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _mapperMock.Verify(x => x.Map<UserDto>(createdUser), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCancellationTokenCancelled_ShouldPropagateCancellation()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateUserCommand(
            tenantId,
            "test@example.com",
            "John",
            "Doe");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        var cancellationException = new OperationCanceledException();
        _orchestratorMock
            .Setup(x => x.CreateUserAsync(tenantId, "test@example.com", "John", "Doe", null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(cancellationException);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, cts.Token);

        // Assert
        // Handler оборачивает OperationCanceledException в InvalidOperationException
        await act.Should().ThrowAsync<InvalidOperationException>()
            .Where(ex => ex.InnerException is OperationCanceledException);
    }
}
