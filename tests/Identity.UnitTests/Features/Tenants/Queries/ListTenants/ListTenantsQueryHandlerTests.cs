namespace Identity.UnitTests.Features.Tenants.Queries.ListTenants;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Common.Models;
using Identity.Application.DTOs;
using Identity.Application.Features.Tenants.Queries.ListTenants;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Common.TestDataBuilders;
using Common.TestHelpers;
using Common.TestHelpers.ObjectMothers;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для ListTenantsQueryHandler.
/// </summary>
public sealed class ListTenantsQueryHandlerTests
{
    private readonly Mock<ITenantRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly ListTenantsQueryHandler _handler;

    public ListTenantsQueryHandlerTests()
    {
        _repositoryMock = new Mock<ITenantRepository>();
        _mapperMock = new Mock<IMapper>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new ListTenantsQueryHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTenantsExist_ShouldReturnPagedResult()
    {
        // Arrange
        Tenant tenant1 = new TenantBuilder()
            .WithId(Guid.NewGuid())
            .WithName("Tenant 1")
            .WithSlug("tenant-1")
            .Build();

        Tenant tenant2 = new TenantBuilder()
            .WithId(Guid.NewGuid())
            .WithName("Tenant 2")
            .WithSlug("tenant-2")
            .Build();

        var tenants = new List<Tenant> { tenant1, tenant2 };
        var tenantDtos = tenants.Select(t => TenantDtoMother.Create(t.Id, t.Name, t.Slug)).ToList();

        var query = new ListTenantsQuery(1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _repositoryMock.Setup(x => x.GetPagedAsync(0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenants);

        _mapperMock.Setup(x => x.Map<TenantDto>(tenant1))
            .Returns(tenantDtos[0]);
        _mapperMock.Setup(x => x.Map<TenantDto>(tenant2))
            .Returns(tenantDtos[1]);

        // Act
        PagedResult<TenantDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
        result.HasPreviousPage.Should().BeFalse();
        result.HasNextPage.Should().BeFalse();

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "tenant.list");
    }

    [Fact]
    public async Task Handle_WhenNoTenants_ShouldReturnEmptyPagedResult()
    {
        // Arrange
        var query = new ListTenantsQuery(1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _repositoryMock.Setup(x => x.GetPagedAsync(0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Tenant>());

        // Act
        PagedResult<TenantDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(0);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "tenant.list");
    }

    [Theory]
    [InlineData(1, 10, 0, 10, 5, 1, false, false)] // First page, exact count
    [InlineData(2, 10, 10, 10, 25, 3, true, true)] // Middle page
    [InlineData(3, 10, 20, 10, 25, 3, true, false)] // Last page
    [InlineData(1, 5, 0, 5, 10, 2, false, true)] // Small page size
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
        var query = new ListTenantsQuery(pageNumber, pageSize);
        var tenants = Enumerable.Range(0, Math.Min(pageSize, totalCount - expectedSkip))
            .Select(i => new TenantBuilder()
                .WithId(Guid.NewGuid())
                .WithName($"Tenant {i}")
                .WithSlug($"tenant-{i}")
                .Build())
            .ToList();

        _repositoryMock.Setup(x => x.GetCountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(totalCount);
        _repositoryMock.Setup(x => x.GetPagedAsync(expectedSkip, expectedTake, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenants);

        foreach (Tenant tenant in tenants)
        {
            _mapperMock.Setup(x => x.Map<TenantDto>(tenant))
                .Returns(TenantDtoMother.Create(tenant.Id, tenant.Name, tenant.Slug));
        }

        // Act
        PagedResult<TenantDto> result = await _handler.Handle(query, CancellationToken.None);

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
        var query = new ListTenantsQuery(1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "tenant.list", "error");
    }
}
