namespace Identity.Application.Features.Tenants.Commands.DeleteTenant;

using MediatR;

/// <summary>
/// Команда для удаления арендатора.
/// </summary>
public sealed record DeleteTenantCommand(Guid Id)
    : IRequest;
