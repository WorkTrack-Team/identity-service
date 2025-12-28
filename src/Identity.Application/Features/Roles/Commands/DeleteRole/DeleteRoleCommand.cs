namespace Identity.Application.Features.Roles.Commands.DeleteRole;

using MediatR;

/// <summary>
/// Команда для удаления роли.
/// </summary>
public sealed record DeleteRoleCommand(Guid Id)
    : IRequest;
