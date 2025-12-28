namespace Identity.Application.Features.Users.Commands.RemoveRole;

using MediatR;
using DTOs;

/// <summary>
/// Команда для удаления роли у пользователя.
/// </summary>
public sealed record RemoveRoleFromUserCommand(
    Guid UserId,
    Guid RoleId)
    : IRequest<UserDto>;
