using Identity.Application.Features.Users.Queries.GetUserPermissions;
using Identity.Domain.Authorization;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Users.Queries.GetUserPermissions;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для GetUserPermissionsQueryHandler.
/// </summary>
public sealed class GetUserPermissionsQueryHandlerTests
{
    private readonly Mock<IAuthorizationEngine> _authorizationEngineMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly GetUserPermissionsQueryHandler _handler;

    public GetUserPermissionsQueryHandlerTests()
    {
        _authorizationEngineMock = new Mock<IAuthorizationEngine>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new GetUserPermissionsQueryHandler(
            _authorizationEngineMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenValidRequest_ShouldReturnPermissions()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetUserPermissionsQuery(userId, tenantId);

        var permissions = new List<string> { "User.Read", "User.Write", "Role.Read" };

        _authorizationEngineMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        IReadOnlyCollection<string> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(3);
        result.Should().Contain("User.Read");
        result.Should().Contain("User.Write");
        result.Should().Contain("Role.Read");

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "user.permissions.get",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoPermissions_ShouldReturnEmptyCollection()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetUserPermissionsQuery(userId, tenantId);

        var permissions = new List<string>();

        _authorizationEngineMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        // Act
        IReadOnlyCollection<string> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WhenExceptionThrown_ShouldPropagateException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetUserPermissionsQuery(userId, tenantId);

        var exception = new InvalidOperationException("Test error");

        _authorizationEngineMock.Setup(x => x.GetUserPermissionsAsync(
                userId,
                tenantId,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        MetricsVerificationHelper.VerifyErrorMetric(_metricsMock, "user.permissions.get", "error");
    }
}
