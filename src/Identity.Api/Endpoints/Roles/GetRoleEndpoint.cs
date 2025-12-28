using Identity.Api.Endpoints.Roles.Requests;

namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Roles.Queries.GetRole;

/// <summary>
/// API endpoint для получения роли по ID.
/// </summary>
internal sealed class GetRoleEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<GetRoleRequest, RoleResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/roles/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает роль по ID";
            s.Description = "Возвращает данные роли по указанному идентификатору";
            s.Responses[200] = "Роль найдена";
            s.Responses[404] = "Роль не найдена";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetRoleQuery(request.Id);

        RoleDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        RoleResponseDto response = mapper.Map<RoleResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
