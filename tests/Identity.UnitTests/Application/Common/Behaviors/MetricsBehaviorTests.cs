namespace Identity.UnitTests.Application.Common.Behaviors;

using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Application.Common.Behaviors;
using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.CreateUser;
using FluentAssertions;
using MediatR;
using Moq;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Unit тесты для MetricsBehavior.
/// </summary>
public sealed class MetricsBehaviorTests
{
    private readonly Mock<IWorkTrackMetrics> _metricsMock;
    private readonly Mock<IDisposable> _timerMock;
    private readonly MetricsBehavior<CreateUserCommand, UserDto> _behavior;

    public MetricsBehaviorTests()
    {
        _metricsMock = new Mock<IWorkTrackMetrics>();
        _timerMock = new Mock<IDisposable>();

        _metricsMock
            .Setup(x => x.RecordDuration(It.IsAny<string>(), It.IsAny<object>()))
            .Returns(_timerMock.Object);

        _behavior = new MetricsBehavior<CreateUserCommand, UserDto>(_metricsMock.Object);
    }

    [Fact]
    public async Task Handle_SuccessfulRequest_ShouldRecordMetrics()
    {
        // Arrange
        var request = new CreateUserCommand(
            Guid.NewGuid(),
            "test@example.com",
            "John",
            "Doe");

        var response = new UserDto(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "test@example.com",
            "John",
            "Doe",
            null,
            true,
            [],
            DateTime.UtcNow,
            null,
            null,
            null);

        RequestHandlerDelegate<UserDto> next = _ => Task.FromResult(response);

        // Act
        UserDto result = await _behavior.Handle(request, next, CancellationToken.None);

        // Assert
        result.Should().Be(response);
        _metricsMock.Verify(
            x => x.RecordDuration(It.Is<string>(s => s.Contains("duration")), It.IsAny<object>()),
            Times.Once);
        _metricsMock.Verify(
            x => x.IncrementCounter(It.Is<string>(s => s.Contains("success")), It.IsAny<object>()),
            Times.Once);
        _timerMock.Verify(x => x.Dispose(), Times.Once);
    }

    [Fact]
    public async Task Handle_FailedRequest_ShouldRecordErrorMetrics()
    {
        // Arrange
        var request = new CreateUserCommand(
            Guid.NewGuid(),
            "test@example.com",
            "John",
            "Doe");

        var exception = new InvalidOperationException("Test error");

        RequestHandlerDelegate<UserDto> next = _ => throw exception;

        // Act
        Func<Task> act = async () => await _behavior.Handle(request, next, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        _metricsMock.Verify(
            x => x.RecordException(It.Is<Exception>(e => e == exception), It.IsAny<object>()),
            Times.Once);
        _metricsMock.Verify(
            x => x.IncrementCounter(It.Is<string>(s => s.Contains("error")), It.IsAny<object>()),
            Times.Once);
        _timerMock.Verify(x => x.Dispose(), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldDisposeTimer_EvenOnException()
    {
        // Arrange
        var request = new CreateUserCommand(
            Guid.NewGuid(),
            "test@example.com",
            "John",
            "Doe");

        RequestHandlerDelegate<UserDto> next = _ => throw new InvalidOperationException("Test error");

        // Act
        try
        {
            await _behavior.Handle(request, next, CancellationToken.None);
        }
        catch (InvalidOperationException)
        {
            // Expected - тест проверяет, что timer освобождается даже при исключении
        }

        // Assert
        _timerMock.Verify(x => x.Dispose(), Times.Once);
    }
}
