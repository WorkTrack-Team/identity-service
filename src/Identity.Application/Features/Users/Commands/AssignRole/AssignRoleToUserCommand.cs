namespace Identity.Application.Features.Users.Commands.AssignRole;

using MediatR;
using DTOs;

/// <summary>
/// Команда для назначения роли пользователю.
/// </summary>
public sealed record AssignRoleToUserCommand(
    Guid UserId,
    Guid RoleId)
    : IRequest<UserDto>;
