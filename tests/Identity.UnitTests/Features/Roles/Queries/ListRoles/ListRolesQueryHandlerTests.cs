namespace Identity.UnitTests.Features.Roles.Queries.ListRoles;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Common.Models;
using Identity.Application.DTOs;
using Identity.Application.Features.Roles.Queries.ListRoles;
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
/// Unit тесты для ListRolesQueryHandler.
/// </summary>
public sealed class ListRolesQueryHandlerTests
{
    private readonly Mock<IRoleRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly ListRolesQueryHandler _handler;

    public ListRolesQueryHandlerTests()
    {
        _repositoryMock = new Mock<IRoleRepository>();
        _mapperMock = new Mock<IMapper>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new ListRolesQueryHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRolesExist_ShouldReturnPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        Role role1 = new RoleBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(tenantId)
            .WithName("Admin")
            .Build();

        Role role2 = new RoleBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(tenantId)
            .WithName("User")
            .Build();

        var roles = new List<Role> { role1, role2 };
        RoleDto[] roleDtos =
        [
            RoleDtoMother.Create(role1.Id, tenantId, role1.Name, role1.Description, role1.IsSystem),
            RoleDtoMother.Create(role2.Id, tenantId, role2.Name, role2.Description, role2.IsSystem)
        ];

        var query = new ListRolesQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(roles);

        _mapperMock.Setup(x => x.Map<RoleDto>(role1))
            .Returns(roleDtos[0]);
        _mapperMock.Setup(x => x.Map<RoleDto>(role2))
            .Returns(roleDtos[1]);

        // Act
        PagedResult<RoleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "role.list");
    }

    [Fact]
    public async Task Handle_WhenNoRoles_ShouldReturnEmptyPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListRolesQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role>());

        // Act
        PagedResult<RoleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "role.list");
    }

    [Theory]
    [InlineData(1, 10, 0, 10, 20, 2, false, true)]
    [InlineData(2, 10, 10, 10, 20, 2, true, false)]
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
        var query = new ListRolesQuery(tenantId, pageNumber, pageSize);
        var roles = Enumerable.Range(0, Math.Min(pageSize, totalCount - expectedSkip))
            .Select(i => new RoleBuilder()
                .WithId(Guid.NewGuid())
                .WithTenantId(tenantId)
                .WithName($"Role{i}")
                .Build())
            .ToList();

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(totalCount);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, expectedSkip, expectedTake, It.IsAny<CancellationToken>()))
            .ReturnsAsync(roles);

        foreach (Role role in roles)
        {
            _mapperMock.Setup(x => x.Map<RoleDto>(role))
                .Returns(RoleDtoMother.Create(role.Id, tenantId, role.Name, role.Description, role.IsSystem));
        }

        // Act
        PagedResult<RoleDto> result = await _handler.Handle(query, CancellationToken.None);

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
        var query = new ListRolesQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "role.list", "error");
    }
}
