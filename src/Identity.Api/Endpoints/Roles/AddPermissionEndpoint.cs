namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Roles.Commands.AddPermission;
using Requests;

/// <summary>
/// API endpoint для добавления разрешения роли.
/// </summary>
internal sealed class AddPermissionEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<AddPermissionRequest, RoleResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/roles/{roleId}/permissions/{permissionId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Добавляет разрешение роли";
            s.Description = "Добавляет указанное разрешение роли";
            s.Responses[200] = "Разрешение успешно добавлено";
            s.Responses[400] = "Некорректные данные запроса или разрешение и роль принадлежат разным арендаторам";
            s.Responses[404] = "Роль или разрешение не найдены";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(AddPermissionRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new AddPermissionToRoleCommand(
            request.RoleId,
            request.PermissionId);

        RoleDto result = await sender.Send(command, ct);

        RoleResponseDto response = mapper.Map<RoleResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
