namespace Identity.Api.Endpoints.Tenants;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Tenants.Commands.UpdateTenant;
using Requests;

/// <summary>
/// API endpoint для обновления арендатора.
/// </summary>
internal sealed class UpdateTenantEndpoint(ISender sender)
    : Endpoint<UpdateTenantRequest, TenantResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Put("/api/v1/tenants/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Обновляет арендатора";
            s.Description = "Обновляет данные арендатора по указанному идентификатору";
            s.Responses[200] = "Арендатор успешно обновлен";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Арендатор не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(UpdateTenantRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new UpdateTenantCommand(
            request.Id,
            request.Name);

        TenantDto result = await sender.Send(command, ct);

        var response = new TenantResponseDto
        {
            Id = result.Id,
            Name = result.Name,
            Slug = result.Slug,
            IsActive = result.IsActive,
            CreatedAt = result.CreatedAt,
            UpdatedAt = result.UpdatedAt,
            CreatedBy = result.CreatedBy,
            UpdatedBy = result.UpdatedBy,
        };

        await Send.OkAsync(response, ct);
    }
}
