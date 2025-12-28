using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Commands.CreateRole;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Roles.Commands.CreateRole;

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
/// Unit тесты для CreateRoleCommandHandler.
/// </summary>
public sealed class CreateRoleCommandHandlerTests
{
    private readonly Mock<IRoleRepository> _roleRepositoryMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IIntegrationEventPublisher> _eventPublisherMock;
    private readonly CreateRoleCommandHandler _handler;

    public CreateRoleCommandHandlerTests()
    {
        _roleRepositoryMock = new Mock<IRoleRepository>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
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

        _handler = new CreateRoleCommandHandler(
            _roleRepositoryMock.Object,
            _tenantRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object,
            _eventPublisherMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCreateRole()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new CreateRoleCommand(
            tenantId,
            "Admin",
            "Administrator role",
            false);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, "Admin", "Administrator role", false);

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _roleRepositoryMock.Setup(x => x.ExistsByNameAsync(tenantId, "Admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<RoleDto>(It.IsAny<Role>()))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(roleDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        _roleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Role>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(
            x => x.PublishAsync(
                It.Is<IIntegrationEvent>(e => e.GetType().Name == "RoleCreatedIntegrationEvent"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "role.created");
    }

    [Fact]
    public async Task Handle_WhenTenantNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateRoleCommand(
            tenantId,
            "Admin",
            "Administrator role",
            false);

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with id '{tenantId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "role.create",
                It.Is<object>(o => o.ToString()!.Contains("tenant_not_found"))),
            Times.Once);
        _roleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Role>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenRoleNameExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateRoleCommand(
            tenantId,
            "Admin",
            "Administrator role",
            false);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _roleRepositoryMock.Setup(x => x.ExistsByNameAsync(tenantId, "Admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with name 'Admin' already exists in tenant '{tenantId}'.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "role.create", "name_exists");
        _roleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Role>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenSystemRole_ShouldCreateSystemRole()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        var command = new CreateRoleCommand(
            tenantId,
            "SystemAdmin",
            "System Administrator",
            true);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, "SystemAdmin", "System Administrator", true);

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _roleRepositoryMock.Setup(x => x.ExistsByNameAsync(tenantId, "SystemAdmin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<RoleDto>(It.IsAny<Role>()))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(roleDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_WhenInvalidName_ShouldThrowArgumentException(string? name)
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateRoleCommand(tenantId, name!, "Description", false);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_WhenVeryLongName_ShouldCreateRole()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();
        string longName = new ('A', 200); // Очень длинное имя
        var command = new CreateRoleCommand(tenantId, longName, "Description", false);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, longName, "Description", false);

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _roleRepositoryMock.Setup(x => x.ExistsByNameAsync(tenantId, longName, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<RoleDto>(It.IsAny<Role>()))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(longName);
    }
}
