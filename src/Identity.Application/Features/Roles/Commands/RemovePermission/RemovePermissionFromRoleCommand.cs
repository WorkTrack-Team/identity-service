namespace Identity.Application.Features.Roles.Commands.RemovePermission;

using MediatR;
using DTOs;

/// <summary>
/// Команда для удаления разрешения у роли.
/// </summary>
public sealed record RemovePermissionFromRoleCommand(
    Guid RoleId,
    Guid PermissionId)
    : IRequest<RoleDto>;
