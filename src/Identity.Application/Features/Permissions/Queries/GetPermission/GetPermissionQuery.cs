namespace Identity.Application.Features.Permissions.Queries.GetPermission;

using MediatR;
using DTOs;

/// <summary>
/// Запрос для получения разрешения по ID.
/// </summary>
public sealed record GetPermissionQuery(Guid Id)
    : IRequest<PermissionDto?>;
