namespace Identity.Application.Features.Permissions.Commands.CreatePermission;

using MediatR;
using DTOs;

/// <summary>
/// Команда для создания нового разрешения.
/// </summary>
public sealed record CreatePermissionCommand(
    Guid TenantId,
    string Resource,
    string Action,
    string? Field = null,
    string? Description = null)
    : IRequest<PermissionDto>;
