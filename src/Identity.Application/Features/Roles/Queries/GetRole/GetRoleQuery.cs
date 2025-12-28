namespace Identity.Application.Features.Roles.Queries.GetRole;

using MediatR;
using DTOs;

/// <summary>
/// Запрос для получения роли по ID.
/// </summary>
public sealed record GetRoleQuery(Guid Id)
    : IRequest<RoleDto?>;
