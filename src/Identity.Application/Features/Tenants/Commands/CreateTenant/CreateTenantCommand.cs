namespace Identity.Application.Features.Tenants.Commands.CreateTenant;

using MediatR;
using DTOs;

/// <summary>
/// Команда для создания нового арендатора.
/// </summary>
public sealed record CreateTenantCommand(
    string Name,
    string Slug)
    : IRequest<TenantDto>;
