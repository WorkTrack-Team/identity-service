namespace Identity.Application.Features.Roles.Commands.UpdateRole;

using MediatR;
using DTOs;

/// <summary>
/// Команда для обновления роли.
/// </summary>
public sealed record UpdateRoleCommand(
    Guid Id,
    string? Name = null,
    string? Description = null)
    : IRequest<RoleDto>;
