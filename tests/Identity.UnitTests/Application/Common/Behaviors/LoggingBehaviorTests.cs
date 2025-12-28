using Identity.Application.Common.Behaviors;
using Identity.Application.DTOs;
using Identity.Application.Features.Users.Commands.CreateUser;

namespace Identity.UnitTests.Application.Common.Behaviors;

using System;
using System.Threading;
using System.Threading.Tasks;

using FluentAssertions;
using MediatR;
using Moq;
using Serilog;
using Xunit;

/// <summary>
/// Unit тесты для LoggingBehavior.
/// </summary>
public sealed class LoggingBehaviorTests
{
    private readonly Mock<ILogger> _loggerMock;
    private readonly LoggingBehavior<CreateUserCommand, UserDto> _behavior;

    public LoggingBehaviorTests()
    {
        _loggerMock = new Mock<ILogger>();
        _behavior = new LoggingBehavior<CreateUserCommand, UserDto>(_loggerMock.Object);
    }

    [Fact]
    public async Task Handle_SuccessfulRequest_ShouldLogDebug()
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
        _loggerMock.Verify(
            x => x.Debug(
                "Handling {RequestName} with {@Request}",
                It.IsAny<string>(),
                It.IsAny<object>()),
            Times.Once);
        _loggerMock.Verify(
            x => x.Debug(
                "Handled {RequestName} successfully",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_FailedRequest_ShouldLogError()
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
        _loggerMock.Verify(
            x => x.Error(
                It.Is<Exception>(e => e == exception),
                "Error handling {RequestName} with {@Request}",
                It.IsAny<string>(),
                It.IsAny<object>()),
            Times.Once);
    }
}
