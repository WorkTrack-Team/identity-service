using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Queries.GetRole;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Roles.Queries.GetRole;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для GetRoleQueryHandler.
/// </summary>
public sealed class GetRoleQueryHandlerTests
{
    private readonly Mock<IRoleRepository> _repositoryMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetRoleQueryHandler _handler;

    public GetRoleQueryHandlerTests()
    {
        _repositoryMock = new Mock<IRoleRepository>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new GetRoleQueryHandler(
            _repositoryMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRoleExists_ShouldReturnRoleDto()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetRoleQuery(roleId);

        var role = new Role(
            roleId,
            tenantId,
            "TestRole",
            "Test description",
            false,
            null);

        RoleDto roleDto = RoleDtoMother.Create(roleId, tenantId, "TestRole", "Test description", false);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _mapperMock.Setup(x => x.Map<RoleDto>(role))
            .Returns(roleDto);

        // Act
        RoleDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(roleId);
        result.Name.Should().Be("TestRole");
        result.Description.Should().Be("Test description");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "role.get",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRoleNotFound_ShouldReturnNull()
    {
        // Arrange
        var roleId = Guid.NewGuid();
        var query = new GetRoleQuery(roleId);

        _repositoryMock.Setup(x => x.GetByIdAsync(roleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Role?)null);

        // Act
        RoleDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "role.get", "not_found");
    }
}
