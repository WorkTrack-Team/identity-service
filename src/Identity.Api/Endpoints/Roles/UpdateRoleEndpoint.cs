namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Roles.Commands.UpdateRole;
using Requests;

/// <summary>
/// API endpoint для обновления роли.
/// </summary>
internal sealed class UpdateRoleEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<UpdateRoleRequest, RoleResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Put("/api/v1/roles/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Обновляет роль";
            s.Description = "Обновляет данные роли по указанному идентификатору";
            s.Responses[200] = "Роль успешно обновлена";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Роль не найдена";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(UpdateRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new UpdateRoleCommand(
            request.Id,
            request.Name,
            request.Description);

        RoleDto result = await sender.Send(command, ct);

        RoleResponseDto response = mapper.Map<RoleResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
