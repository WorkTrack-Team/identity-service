namespace Identity.Api.Endpoints.Permissions;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.DTOs;
using Identity.Application.Features.Permissions.Queries.GetPermission;
using Requests;

/// <summary>
/// API endpoint для получения разрешения по ID.
/// </summary>
internal sealed class GetPermissionEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<GetPermissionRequest, PermissionResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/permissions/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает разрешение по ID";
            s.Description = "Возвращает данные разрешения по указанному идентификатору";
            s.Responses[200] = "Разрешение найдено";
            s.Responses[404] = "Разрешение не найдено";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetPermissionRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetPermissionQuery(request.Id);

        PermissionDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        PermissionResponseDto response = mapper.Map<PermissionResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
