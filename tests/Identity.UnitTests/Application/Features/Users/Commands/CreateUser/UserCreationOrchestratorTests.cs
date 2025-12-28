using Identity.Application.Features.Users.Commands.CreateUser;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;

namespace Identity.UnitTests.Application.Features.Users.Commands.CreateUser;

using System;
using System.Threading;
using System.Threading.Tasks;

using FluentAssertions;
using Moq;
using WorkTrack.ServiceFoundation.Time;
using Xunit;

/// <summary>
/// Unit тесты для UserCreationOrchestrator.
/// </summary>
public sealed class UserCreationOrchestratorTests
{
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUserSynchronizationService> _userSynchronizationServiceMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly UserCreationOrchestrator _orchestrator;

    public UserCreationOrchestratorTests()
    {
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _userSynchronizationServiceMock = new Mock<IUserSynchronizationService>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);

        _orchestrator = new UserCreationOrchestrator(
            _tenantRepositoryMock.Object,
            _userRepositoryMock.Object,
            _userSynchronizationServiceMock.Object,
            _dateTimeProviderMock.Object);
    }

    [Fact]
    public async Task CreateUserAsync_ValidInput_ShouldCreateUser()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock
            .Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(tenantId, TestConstants.TestEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        User result = await _orchestrator.CreateUserAsync(
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be(TestConstants.TestEmail);
        result.FirstName.Should().Be(TestConstants.TestFirstName);
        result.LastName.Should().Be(TestConstants.TestLastName);
        result.TenantId.Should().Be(tenantId);
        result.DomainEvents.Should().Contain(e => e is Identity.Domain.DomainEvents.UserCreatedEvent);

        _userRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_TenantNotFound_ShouldThrowException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        _tenantRepositoryMock
            .Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        Func<Task> act = async () => await _orchestrator.CreateUserAsync(
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Tenant with id '{tenantId}' not found*");
    }

    [Fact]
    public async Task CreateUserAsync_EmailExists_ShouldThrowException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock
            .Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(tenantId, TestConstants.TestEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _orchestrator.CreateUserAsync(
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*User with email '{TestConstants.TestEmail}' already exists*");
    }

    [Fact]
    public async Task CreateUserAsync_WithKeycloakUserId_ShouldNotSynchronize()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock
            .Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(tenantId, TestConstants.TestEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        User result = await _orchestrator.CreateUserAsync(
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            TestConstants.TestKeycloakUserId,
            CancellationToken.None);

        // Assert
        result.KeycloakUserId.Should().Be(TestConstants.TestKeycloakUserId);
        _userSynchronizationServiceMock.Verify(
            x => x.CreateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateUserAsync_WithoutKeycloakUserId_ShouldSynchronize()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        string syncedKeycloakUserId = "synced-keycloak-123";
        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock
            .Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(tenantId, TestConstants.TestEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _userSynchronizationServiceMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(syncedKeycloakUserId);

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        User result = await _orchestrator.CreateUserAsync(
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            CancellationToken.None);

        // Assert
        result.KeycloakUserId.Should().Be(syncedKeycloakUserId);
        result.DomainEvents.Should().Contain(e => e is Identity.Domain.DomainEvents.UserCreatedEvent);
        _userSynchronizationServiceMock.Verify(
            x => x.CreateUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
