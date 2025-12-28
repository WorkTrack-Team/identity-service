namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Users.Commands.RemoveRole;
using Requests;

/// <summary>
/// API endpoint для удаления роли у пользователя.
/// </summary>
internal sealed class RemoveRoleEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<RemoveRoleRequest, UserResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/users/{userId}/roles/{roleId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет роль у пользователя";
            s.Description = "Удаляет указанную роль у пользователя";
            s.Responses[200] = "Роль успешно удалена";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Пользователь или роль не найдены";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(RemoveRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new RemoveRoleFromUserCommand(
            request.UserId,
            request.RoleId);

        UserDto result = await sender.Send(command, ct);

        UserResponseDto response = mapper.Map<UserResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
