namespace Identity.Application.Features.RBAC.Queries.SimulatePermissions;

using Domain.Authorization;
using MediatR;

/// <summary>
/// Запрос для симуляции разрешений.
/// </summary>
public sealed record SimulatePermissionsQuery(
    Guid? UserId,
    IEnumerable<Guid>? RoleIds,
    Guid TenantId,
    IEnumerable<string> Permissions)
    : IRequest<SimulationResult>;
