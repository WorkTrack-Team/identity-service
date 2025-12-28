namespace Identity.Application.Features.Roles.Commands.AddPermission;

using MediatR;
using DTOs;

/// <summary>
/// Команда для добавления разрешения роли.
/// </summary>
public sealed record AddPermissionToRoleCommand(
    Guid RoleId,
    Guid PermissionId)
    : IRequest<RoleDto>;
