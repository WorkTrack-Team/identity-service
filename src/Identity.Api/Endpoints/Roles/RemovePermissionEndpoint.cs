namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Roles.Commands.RemovePermission;
using Requests;

/// <summary>
/// API endpoint для удаления разрешения у роли.
/// </summary>
internal sealed class RemovePermissionEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<RemovePermissionRequest, RoleResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/roles/{roleId}/permissions/{permissionId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет разрешение у роли";
            s.Description = "Удаляет указанное разрешение у роли";
            s.Responses[200] = "Разрешение успешно удалено";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Роль не найдена";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(RemovePermissionRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new RemovePermissionFromRoleCommand(
            request.RoleId,
            request.PermissionId);

        RoleDto result = await sender.Send(command, ct);

        RoleResponseDto response = mapper.Map<RoleResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
