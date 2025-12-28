namespace Identity.Api.Endpoints.Tenants;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Tenants.Queries.GetTenant;
using Requests;

/// <summary>
/// API endpoint для получения арендатора по ID.
/// </summary>
internal sealed class GetTenantEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<GetTenantRequest, TenantResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/tenants/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает арендатора по ID";
            s.Description = "Возвращает данные арендатора по указанному идентификатору";
            s.Responses[200] = "Арендатор найден";
            s.Responses[404] = "Арендатор не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetTenantRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetTenantQuery(request.Id);

        TenantDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        TenantResponseDto response = mapper.Map<TenantResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
