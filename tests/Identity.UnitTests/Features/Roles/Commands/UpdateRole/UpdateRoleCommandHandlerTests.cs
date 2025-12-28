using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Commands.UpdateRole;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Roles.Commands.UpdateRole;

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
/// Unit тесты для UpdateRoleCommandHandler.
/// </summary>
public sealed class UpdateRoleCommandHandlerTests
{
    private readonly Mock<IRoleRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly UpdateRoleCommandHandler _handler;

    public UpdateRoleCommandHandlerTests()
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

        _handler = new UpdateRoleCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _dateTimeProviderMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldUpdateRole()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new UpdateRoleCommand(
            roleId,
            "UpdatedRole",
            "Updated description");

        var role = new Role(
            roleId,
            tenantId,
            "OriginalRole",
            "Original description",
            false,
            _dateTimeProviderMock.Object);

        var roleDto = new RoleDto(
            roleId,
            tenantId,
            "UpdatedRole",
            "Updated description",
            false,
            [],
            DateTime.UtcNow,
            DateTime.UtcNow,
            null,
            null);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(roleDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "role.updated");
    }

    [Fact]
    public async Task Handle_WhenRoleNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var command = new UpdateRoleCommand(roleId, "UpdatedRole", "Updated description");

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Role with id '{roleId}' not found.");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "role.update",
                It.Is<object>(o => o.ToString()!.Contains("not_found"))),
            Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("UpdatedRole", null, "UpdatedRole", "Original description")]
    [InlineData(null, "Updated description", "OriginalRole", "Updated description")]
    [InlineData("   ", "Updated description", "OriginalRole", "Updated description")]
    public async Task Handle_WhenPartialUpdate_ShouldUpdateOnlyProvidedFields(
        string? name,
        string? description,
        string expectedName,
        string expectedDescription)
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new UpdateRoleCommand(roleId, name, description);

        var role = new Role(
            roleId,
            tenantId,
            "OriginalRole",
            "Original description",
            false,
            _dateTimeProviderMock.Object);

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, expectedName, expectedDescription, false);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Name.Should().Be(expectedName);
        result.Description.Should().Be(expectedDescription);
    }
}
