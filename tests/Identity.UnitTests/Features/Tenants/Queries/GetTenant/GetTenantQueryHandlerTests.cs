using Identity.Application.DTOs;
using Identity.Application.Features.Tenants.Queries.GetTenant;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;
using Identity.UnitTests.Common.TestHelpers.ObjectMothers;

namespace Identity.UnitTests.Features.Tenants.Queries.GetTenant;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для GetTenantQueryHandler.
/// </summary>
public sealed class GetTenantQueryHandlerTests
{
    private readonly Mock<ITenantRepository> _repositoryMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetTenantQueryHandler _handler;

    public GetTenantQueryHandlerTests()
    {
        _repositoryMock = new Mock<ITenantRepository>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new GetTenantQueryHandler(
            _repositoryMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenTenantExists_ShouldReturnTenantDto()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new GetTenantQuery(tenantId);

        Tenant tenant = new TenantBuilder()
            .WithId(tenantId)
            .WithName(TestConstants.TestTenantName)
            .WithSlug(TestConstants.TestTenantSlug)
            .Build();

        TenantDto tenantDto = TenantDtoMother.Create(tenantId, TestConstants.TestTenantName, TestConstants.TestTenantSlug);

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mapperMock.Setup(x => x.Map<TenantDto>(tenant))
            .Returns(tenantDto);

        // Act
        TenantDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tenantId);
        result.Name.Should().Be(TestConstants.TestTenantName);
        result.Slug.Should().Be(TestConstants.TestTenantSlug);

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "tenant.get",
                It.Is<object>(o => o.ToString()!.Contains("success"))),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenTenantNotFound_ShouldReturnNull()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new GetTenantQuery(tenantId);

        _repositoryMock.Setup(x => x.GetByIdAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act
        TenantDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "tenant.get", "not_found");
    }
}
