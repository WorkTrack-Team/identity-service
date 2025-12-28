namespace Identity.Application.Features.Users.Commands.DeleteUser;

using MediatR;

/// <summary>
/// Команда для удаления пользователя.
/// </summary>
public sealed record DeleteUserCommand(Guid Id)
    : IRequest;
