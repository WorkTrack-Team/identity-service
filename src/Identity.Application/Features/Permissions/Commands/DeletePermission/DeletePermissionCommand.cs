namespace Identity.Application.Features.Permissions.Commands.DeletePermission;

using MediatR;

/// <summary>
/// Команда для удаления разрешения.
/// </summary>
public sealed record DeletePermissionCommand(Guid Id)
    : IRequest;
