namespace Identity.Api.Endpoints.Tenants;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Identity.Application.Features.Tenants.Commands.DeleteTenant;
using Requests;

/// <summary>
/// API endpoint для удаления арендатора.
/// </summary>
internal sealed class DeleteTenantEndpoint(ISender sender)
    : Endpoint<DeleteTenantRequest>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/tenants/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет арендатора";
            s.Description = "Выполняет мягкое удаление арендатора по указанному идентификатору";
            s.Responses[204] = "Арендатор успешно удален";
            s.Responses[404] = "Арендатор не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(DeleteTenantRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new DeleteTenantCommand(request.Id);

        await sender.Send(command, ct);

        await Send.NoContentAsync(ct);
    }
}
