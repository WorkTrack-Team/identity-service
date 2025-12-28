namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Identity.Application.Features.Roles.Commands.DeleteRole;
using Requests;

/// <summary>
/// API endpoint для удаления роли.
/// </summary>
internal sealed class DeleteRoleEndpoint(ISender sender)
    : Endpoint<DeleteRoleRequest>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/roles/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет роль";
            s.Description = "Выполняет мягкое удаление роли по указанному идентификатору";
            s.Responses[204] = "Роль успешно удалена";
            s.Responses[404] = "Роль не найдена";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(DeleteRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new DeleteRoleCommand(request.Id);

        await sender.Send(command, ct);

        await Send.NoContentAsync(ct);
    }
}
