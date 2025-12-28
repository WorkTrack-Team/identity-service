using Identity.Application.DTOs;
using Identity.Application.Features.Permissions.Commands.CreatePermission;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Permissions.Commands.CreatePermission;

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
/// Unit тесты для CreatePermissionCommandHandler.
/// </summary>
public sealed class CreatePermissionCommandHandlerTests
{
    private readonly Mock<IPermissionRepository> _permissionRepositoryMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CreatePermissionCommandHandler _handler;

    public CreatePermissionCommandHandlerTests()
    {
        _permissionRepositoryMock = new Mock<IPermissionRepository>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _dateTimeProviderMock.Setup(x => x.UtcNow).Returns(DateTime.UtcNow);
        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _handler = new CreatePermissionCommandHandler(
            _permissionRepositoryMock.Object,
            _tenantRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldCreatePermission()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var command = new CreatePermissionCommand(
            tenantId,
            "User",
            "Read",
            null,
            "Read users");

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        PermissionDto permissionDto = PermissionDtoMother.Create(permissionId, tenantId, "User", "Read", null, "Read users");

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _permissionRepositoryMock.Setup(x => x.ExistsAsync(
                tenantId,
                "User",
                "Read",
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<PermissionDto>(It.IsAny<Permission>()))
            .Returns(permissionDto);

        // Act
        PermissionDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(permissionDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        _permissionRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Permission>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.created");
    }

    [Fact]
    public async Task Handle_WhenTenantNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreatePermissionCommand(
            tenantId,
            "User",
            "Read",
            null,
            "Read users");

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Tenant with id '{tenantId}' not found.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "permission.create", "tenant_not_found");
        _permissionRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Permission>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPermissionExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreatePermissionCommand(
            tenantId,
            "User",
            "Read",
            null,
            "Read users");

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _permissionRepositoryMock.Setup(x => x.ExistsAsync(
                tenantId,
                "User",
                "Read",
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Permission 'User.Read' already exists in tenant '{tenantId}'.");

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "permission.create", "permission_exists");
        _permissionRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Permission>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenFieldLevelPermission_ShouldCreateWithField()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var command = new CreatePermissionCommand(
            tenantId,
            "User",
            "Read",
            "Email",
            "Read user email");

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .WithDateTimeProvider(_dateTimeProviderMock.Object)
            .Build();

        var permissionDto = new PermissionDto(
            permissionId,
            tenantId,
            "User",
            "Read",
            "Email",
            "Read user email",
            "User.Email.Read",
            DateTime.UtcNow,
            null,
            null,
            null);

        _tenantRepositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _permissionRepositoryMock.Setup(x => x.ExistsAsync(
                tenantId,
                "User",
                "Read",
                "Email",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mapperMock.Setup(x => x.Map<PermissionDto>(It.IsAny<Permission>()))
            .Returns(permissionDto);

        // Act
        PermissionDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Field.Should().Be("Email");
        result.Resource.Should().Be("User");
        result.Action.Should().Be("Read");
    }

    [Theory]
    [InlineData(null, "Read")]
    [InlineData("", "Read")]
    [InlineData("   ", "Read")]
    [InlineData("User", null)]
    [InlineData("User", "")]
    [InlineData("User", "   ")]
    public async Task Handle_WhenInvalidResourceOrAction_ShouldThrowArgumentException(string? resource, string? action)
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreatePermissionCommand(tenantId, resource!, action!, null, "Description");

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }
}
