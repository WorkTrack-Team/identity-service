namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Users.Commands.AssignRole;
using Requests;

/// <summary>
/// API endpoint для назначения роли пользователю.
/// </summary>
internal sealed class AssignRoleEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<AssignRoleRequest, UserResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/users/{userId}/roles/{roleId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Назначает роль пользователю";
            s.Description = "Добавляет указанную роль пользователю";
            s.Responses[200] = "Роль успешно назначена";
            s.Responses[400] = "Некорректные данные запроса или роль и пользователь принадлежат разным арендаторам";
            s.Responses[404] = "Пользователь или роль не найдены";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(AssignRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new AssignRoleToUserCommand(
            request.UserId,
            request.RoleId);

        UserDto result = await sender.Send(command, ct);

        UserResponseDto response = mapper.Map<UserResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
