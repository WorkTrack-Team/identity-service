namespace Identity.Api.Endpoints.Users.GetUserPermissions;

using Application.Features.Users.Queries.GetUserPermissions;
using FastEndpoints;
using MediatR;
using Requests;

/// <summary>
/// Endpoint для получения всех разрешений пользователя.
/// </summary>
internal sealed class GetUserPermissionsEndpoint(ISender sender)
    : Endpoint<GetUserPermissionsRequest, GetUserPermissionsResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/users/{UserId}/permissions");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получить все разрешения пользователя";
            s.Description = "Возвращает список всех разрешений пользователя на основе его ролей";
            s.Responses[200] = "Список разрешений успешно получен";
            s.Responses[404] = "Пользователь не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetUserPermissionsRequest request, CancellationToken ct)
    {
        GetUserPermissionsQuery query = new (request.UserId, request.TenantId);

        IReadOnlyCollection<string> permissions = await sender.Send(query, ct);

        GetUserPermissionsResponse response = new (permissions);

        await Send.OkAsync(response, ct);
    }
}
