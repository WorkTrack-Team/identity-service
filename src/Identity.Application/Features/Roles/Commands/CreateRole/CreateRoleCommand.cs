namespace Identity.Application.Features.Roles.Commands.CreateRole;

using MediatR;
using DTOs;

/// <summary>
/// Команда для создания новой роли.
/// </summary>
public sealed record CreateRoleCommand(
    Guid TenantId,
    string Name,
    string? Description = null,
    bool IsSystem = false)
    : IRequest<RoleDto>;
