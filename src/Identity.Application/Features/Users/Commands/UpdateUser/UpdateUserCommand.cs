namespace Identity.Application.Features.Users.Commands.UpdateUser;

using MediatR;
using DTOs;

/// <summary>
/// Команда для обновления пользователя.
/// </summary>
public sealed record UpdateUserCommand(
    Guid Id,
    string? FirstName = null,
    string? LastName = null,
    string? Email = null)
    : IRequest<UserDto>;
