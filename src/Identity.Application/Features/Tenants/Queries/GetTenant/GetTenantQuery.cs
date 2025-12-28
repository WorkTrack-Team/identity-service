namespace Identity.Application.Features.Tenants.Queries.GetTenant;

using MediatR;
using DTOs;

/// <summary>
/// Запрос для получения арендатора по ID.
/// </summary>
public sealed record GetTenantQuery(Guid Id)
    : IRequest<TenantDto?>;
