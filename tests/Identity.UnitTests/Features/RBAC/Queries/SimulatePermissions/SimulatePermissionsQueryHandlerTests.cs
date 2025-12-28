namespace Identity.UnitTests.Features.RBAC.Queries.SimulatePermissions;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Features.RBAC.Queries.SimulatePermissions;
using Identity.Domain.Authorization;
using Common.TestHelpers;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для SimulatePermissionsQueryHandler.
/// </summary>
public sealed class SimulatePermissionsQueryHandlerTests
{
    private static readonly string[] _testPermissions = ["Resource.Action", "Resource2.Action2"];
    private static readonly string[] _singlePermission = ["Resource.Action"];
    private static readonly Dictionary<string, bool> _testHasPermission = new () { { "Resource.Action", true }, { "Resource2.Action2", false } };
    private static readonly Dictionary<string, string> _testExplanations = new () { { "Resource.Action", "Has permission" }, { "Resource2.Action2", "No permission" } };
    private static readonly string[] _testUserPermissions = ["Resource.Action"];
    private static readonly Dictionary<string, bool> _singleHasPermission = new () { { "Resource.Action", true } };
    private static readonly Dictionary<string, string> _singleExplanation = new () { { "Resource.Action", "Has permission" } };

    private readonly Mock<IPermissionSimulator> _simulatorMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly SimulatePermissionsQueryHandler _handler;

    public SimulatePermissionsQueryHandlerTests()
    {
        _simulatorMock = new Mock<IPermissionSimulator>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new SimulatePermissionsQueryHandler(
            _simulatorMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserIdProvided_ShouldCallSimulateByUserIdAsync()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        var query = new SimulatePermissionsQuery(
            userId,
            null,
            tenantId,
            _testPermissions);

        var expectedResult = new SimulationResult(
            _testHasPermission,
            _testExplanations,
            _testUserPermissions);

        _simulatorMock.Setup(x => x.SimulateByUserIdAsync(userId, tenantId, _testPermissions, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        SimulationResult result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(expectedResult);
        _simulatorMock.Verify(x => x.SimulateByUserIdAsync(userId, tenantId, _testPermissions, It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.simulate");
    }

    [Fact]
    public async Task Handle_WhenRoleIdsProvided_ShouldCallSimulateByRoleIdsAsync()
    {
        // Arrange
        var roleId1 = Guid.NewGuid();
        var roleId2 = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        Guid[] roleIds = [roleId1, roleId2];

        var query = new SimulatePermissionsQuery(
            null,
            roleIds,
            tenantId,
            _singlePermission);

        var expectedResult = new SimulationResult(
            _singleHasPermission,
            _singleExplanation,
            _testUserPermissions);

        _simulatorMock.Setup(x => x.SimulateByRoleIdsAsync(roleIds, tenantId, _singlePermission, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        SimulationResult result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(expectedResult);
        _simulatorMock.Verify(x => x.SimulateByRoleIdsAsync(roleIds, tenantId, _singlePermission, It.IsAny<CancellationToken>()), Times.Once);
        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.simulate");
    }

    [Fact]
    public async Task Handle_WhenNeitherUserIdNorRoleIdsProvided_ShouldThrowArgumentException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        var query = new SimulatePermissionsQuery(
            null,
            null,
            tenantId,
            _singlePermission);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Either UserId or RoleIds must be provided*");

        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "permission.simulate", "error");
    }

    [Fact]
    public async Task Handle_WhenEmptyRoleIdsProvided_ShouldThrowArgumentException()
    {
        // Arrange
        var tenantId = Guid.NewGuid();

        var query = new SimulatePermissionsQuery(
            null,
            [],
            tenantId,
            _singlePermission);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*at least one RoleId*");

        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "permission.simulate", "error");
    }

    [Fact]
    public async Task Handle_WhenExceptionThrown_ShouldRecordErrorMetric()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();

        var query = new SimulatePermissionsQuery(
            userId,
            null,
            tenantId,
            _singlePermission);

        _simulatorMock.Setup(x => x.SimulateByUserIdAsync(userId, tenantId, _singlePermission, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("User not found"));

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "permission.simulate", "error");
    }
}
