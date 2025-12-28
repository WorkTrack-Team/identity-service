namespace Identity.Application.Features.Tenants.Commands.UpdateTenant;

using MediatR;
using DTOs;

/// <summary>
/// Команда для обновления арендатора.
/// </summary>
public sealed record UpdateTenantCommand(
    Guid Id,
    string? Name = null)
    : IRequest<TenantDto>;
