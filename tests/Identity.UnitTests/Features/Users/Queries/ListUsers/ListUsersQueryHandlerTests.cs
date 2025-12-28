namespace Identity.UnitTests.Features.Users.Queries.ListUsers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Application.Common.Models;
using Identity.Application.DTOs;
using Identity.Application.Features.Users.Queries.ListUsers;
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
/// Unit тесты для ListUsersQueryHandler.
/// </summary>
public sealed class ListUsersQueryHandlerTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly ListUsersQueryHandler _handler;

    public ListUsersQueryHandlerTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _mapperMock = new Mock<IMapper>();
        _metricsMock = new Mock<IWorkTrackMetrics>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new ListUsersQueryHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _metricsMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUsersExist_ShouldReturnPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        User user1 = new UserBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(tenantId)
            .WithEmail("user1@example.com")
            .WithFirstName("John")
            .WithLastName("Doe")
            .Build();

        User user2 = new UserBuilder()
            .WithId(Guid.NewGuid())
            .WithTenantId(tenantId)
            .WithEmail("user2@example.com")
            .WithFirstName("Jane")
            .WithLastName("Smith")
            .Build();

        var users = new List<User> { user1, user2 };
        UserDto[] userDtos =
        [
            UserDtoMother.Create(user1.Id, tenantId, user1.Email, user1.FirstName, user1.LastName),
            UserDtoMother.Create(user2.Id, tenantId, user2.Email, user2.FirstName, user2.LastName)
        ];

        var query = new ListUsersQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        _mapperMock.Setup(x => x.Map<UserDto>(user1))
            .Returns(userDtos[0]);
        _mapperMock.Setup(x => x.Map<UserDto>(user2))
            .Returns(userDtos[1]);

        // Act
        PagedResult<UserDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.list");
    }

    [Fact]
    public async Task Handle_WhenNoUsers_ShouldReturnEmptyPagedResult()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var query = new ListUsersQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        // Act
        PagedResult<UserDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.list");
    }

    [Theory]
    [InlineData(1, 10, 0, 10, 15, 2, false, true)]
    [InlineData(2, 10, 10, 10, 15, 2, true, false)]
    [InlineData(1, 5, 0, 5, 12, 3, false, true)]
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
        var query = new ListUsersQuery(tenantId, pageNumber, pageSize);
        var users = Enumerable.Range(0, Math.Min(pageSize, totalCount - expectedSkip))
            .Select(i => new UserBuilder()
                .WithId(Guid.NewGuid())
                .WithTenantId(tenantId)
                .WithEmail($"user{i}@example.com")
                .WithFirstName($"User{i}")
                .WithLastName("Test")
                .Build())
            .ToList();

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(totalCount);
        _repositoryMock.Setup(x => x.GetPagedAsync(tenantId, expectedSkip, expectedTake, It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        foreach (User user in users)
        {
            _mapperMock.Setup(x => x.Map<UserDto>(user))
                .Returns(UserDtoMother.Create(user.Id, tenantId, user.Email, user.FirstName, user.LastName));
        }

        // Act
        PagedResult<UserDto> result = await _handler.Handle(query, CancellationToken.None);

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
        var query = new ListUsersQuery(tenantId, 1, 10);

        _repositoryMock.Setup(x => x.GetCountAsync(tenantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        MetricsVerificationHelper.VerifyMetricWithStatus(_metricsMock, "user.list", "error");
    }
}
