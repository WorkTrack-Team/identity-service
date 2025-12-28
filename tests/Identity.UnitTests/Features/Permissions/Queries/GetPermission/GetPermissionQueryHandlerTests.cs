using Identity.Application.DTOs;
using Identity.Application.Features.Permissions.Queries.GetPermission;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Permissions.Queries.GetPermission;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для GetPermissionQueryHandler.
/// </summary>
public sealed class GetPermissionQueryHandlerTests
{
    private readonly Mock<IPermissionRepository> _repositoryMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetPermissionQueryHandler _handler;

    public GetPermissionQueryHandlerTests()
    {
        _repositoryMock = new Mock<IPermissionRepository>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new GetPermissionQueryHandler(
            _repositoryMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPermissionExists_ShouldReturnPermissionDto()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetPermissionQuery(permissionId);

        var permission = new Permission(
            permissionId,
            tenantId,
            "User",
            "Read",
            null,
            "Read users",
            null);

        PermissionDto permissionDto = PermissionDtoMother.Create(permissionId, tenantId, "User", "Read", null, "Read users");

        _repositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permission);
        _mapperMock.Setup(x => x.Map<PermissionDto>(permission))
            .Returns(permissionDto);

        // Act
        PermissionDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(permissionId);
        result.Resource.Should().Be("User");
        result.Action.Should().Be("Read");
        result.Description.Should().Be("Read users");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "permission.get",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPermissionNotFound_ShouldReturnNull()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var query = new GetPermissionQuery(permissionId);

        _repositoryMock.Setup(x => x.GetByIdAsync(permissionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Permission?)null);

        // Act
        PermissionDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "permission.get", "not_found");
    }
}
