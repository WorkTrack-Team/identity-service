namespace Identity.UnitTests.Features.Permissions.Queries.ListPermissions;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Common.Models;
using Identity.Application.DTOs;
using Identity.Application.Features.Permissions.Queries.ListPermissions;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Common.TestHelpers;
using Common.TestHelpers.ObjectMothers;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;

using Xunit;

/// <summary>
/// Unit тесты для ListPermissionsQueryHandler.
/// </summary>
public sealed class ListPermissionsQueryHandlerTests
{
    private readonly Mock<IPermissionRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly ListPermissionsQueryHandler _handler;

    public ListPermissionsQueryHandlerTests()
    {
        _repositoryMock = new Mock<IPermissionRepository>();
        _mapperMock = new Mock<IMapper>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new ListPermissionsQueryHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenPermissionsExist_ShouldReturnPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var permission1 = new Permission(
            Guid.NewGuid(),
            tenantId,
            "Resource1",
            "Action1",
            null,
            null);

        var permission2 = new Permission(
            Guid.NewGuid(),
            tenantId,
            "Resource2",
            "Action2",
            null,
            null);

        var permissions = new List<Permission> { permission1, permission2 };
        PermissionDto[] permissionDtos =
        [
            PermissionDtoMother.Create(permission1.Id, tenantId, permission1.Resource, permission1.Action, permission1.Field, permission1.Description),
            PermissionDtoMother.Create(permission2.Id, tenantId, permission2.Resource, permission2.Action, permission2.Field, permission2.Description)
        ];

        var query = new ListPermissionsQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        _mapperMock.Setup(x => x.Map<PermissionDto>(permission1))
            .Returns(permissionDtos[0]);
        _mapperMock.Setup(x => x.Map<PermissionDto>(permission2))
            .Returns(permissionDtos[1]);

        // Act
        PagedResult<PermissionDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.list");
    }

    [Fact]
    public async Task Handle_WhenNoPermissions_ShouldReturnEmptyPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListPermissionsQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Permission>());

        // Act
        PagedResult<PermissionDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "permission.list");
    }

    [Theory]
    [InlineData(1, 10, 0, 10, 15, 2, false, true)]
    [InlineData(2, 10, 10, 10, 15, 2, true, false)]
    public async Task Handle_WithDifferentPagination_ShouldCalculateCorrectly(
        int pageNumber,
        int pageSize,
        int expectedSkip,
        int expectedTake,
        int totalCount,
        int expectedTotalPages,
        bool expectedHasPrevious,
        bool expectedHasNext)
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListPermissionsQuery(tenantId, pageNumber, pageSize);
        var permissions = Enumerable.Range(0, Math.Min(pageSize, totalCount - expectedSkip))
            .Select(i => new Permission(
                Guid.NewGuid(),
                tenantId,
                $"Resource{i}",
                $"Action{i}",
                null,
                null))
            .ToList();

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(totalCount);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, expectedSkip, expectedTake, It.IsAny<CancellationToken>()))
            .ReturnsAsync(permissions);

        foreach (Permission permission in permissions)
        {
            _mapperMock.Setup(x => x.Map<PermissionDto>(permission))
                .Returns(PermissionDtoMother.Create(permission.Id, tenantId, permission.Resource, permission.Action, permission.Field, permission.Description));
        }

        // Act
        PagedResult<PermissionDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.PageNumber.Should().Be(pageNumber);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(totalCount);
        result.TotalPages.Should().Be(expectedTotalPages);
        result.HasPreviousPage.Should().Be(expectedHasPrevious);
        result.HasNextPage.Should().Be(expectedHasNext);
    }

    [Fact]
    public async Task Handle_WhenExceptionThrown_ShouldRecordErrorMetric()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListPermissionsQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "permission.list", "error");
    }
}
