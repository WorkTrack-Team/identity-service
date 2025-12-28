using Identity.Api.Endpoints.Users.Requests;

namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Users.Commands.UpdateUser;

/// <summary>
/// API endpoint для обновления пользователя.
/// </summary>
internal sealed class UpdateUserEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<UpdateUserRequest, UserResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Put("/api/v1/users/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Обновляет пользователя";
            s.Description = "Обновляет данные пользователя по указанному идентификатору";
            s.Responses[200] = "Пользователь успешно обновлен";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Пользователь не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(UpdateUserRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new UpdateUserCommand(
            request.Id,
            request.FirstName,
            request.LastName,
            request.Email);

        UserDto result = await sender.Send(command, ct);

        UserResponseDto response = mapper.Map<UserResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
