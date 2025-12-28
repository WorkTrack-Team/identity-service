namespace Identity.Api.Endpoints.Permissions;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Identity.Application.Features.Permissions.Commands.DeletePermission;
using Requests;

/// <summary>
/// API endpoint для удаления разрешения.
/// </summary>
internal sealed class DeletePermissionEndpoint(ISender sender)
    : Endpoint<DeletePermissionRequest>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/permissions/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет разрешение";
            s.Description = "Выполняет мягкое удаление разрешения по указанному идентификатору";
            s.Responses[204] = "Разрешение успешно удалено";
            s.Responses[404] = "Разрешение не найдено";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(DeletePermissionRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new DeletePermissionCommand(request.Id);

        await sender.Send(command, ct);

        await Send.NoContentAsync(ct);
    }
}
