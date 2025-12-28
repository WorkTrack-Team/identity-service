using Identity.Application.DTOs;
using Identity.Application.Features.Users.Queries.GetUser;
using Identity.Domain.Entities;
using Identity.Domain.Interfaces;
using Identity.UnitTests.Common;
using Identity.UnitTests.Common.TestDataBuilders;
using Identity.UnitTests.Common.TestHelpers;

namespace Identity.UnitTests.Features.Users.Queries.GetUser;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MapsterMapper;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для GetUserQueryHandler.
/// </summary>
public sealed class GetUserQueryHandlerTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetUserQueryHandler _handler;

    public GetUserQueryHandlerTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _mapperMock = new Mock<IMapper>();

        _metricsMock.Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(Mock.Of<IDisposable>());

        _handler = new GetUserQueryHandler(
            _repositoryMock.Object,
            _metricsMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ShouldReturnUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var query = new GetUserQuery(userId);

        User user = new UserBuilder()
            .WithId(userId)
            .WithTenantId(tenantId)
            .WithEmail(TestConstants.TestEmail)
            .WithFirstName(TestConstants.TestFirstName)
            .WithLastName(TestConstants.TestLastName)
            .Build();

        var userDto = new UserDto(
            userId,
            tenantId,
            TestConstants.TestEmail,
            TestConstants.TestFirstName,
            TestConstants.TestLastName,
            null,
            true,
            [],
            DateTime.UtcNow,
            null,
            null,
            null);

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _mapperMock.Setup(x => x.Map<UserDto>(user))
            .Returns(userDto);

        // Act
        UserDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(userDto, options => options
            .Excluding(dto => dto.CreatedAt)
            .Excluding(dto => dto.UpdatedAt));

        MetricsVerificationHelper.VerifySuccessMetric(_metricsMock, "user.get");
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserQuery(userId);

        _repositoryMock.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        UserDto? result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        _metricsMock.Verify(
            x => x.IncrementCounter(
                "user.get",
                It.Is<object>(o => o.ToString()!.Contains("not_found"))),
            Times.Once);
    }
}
