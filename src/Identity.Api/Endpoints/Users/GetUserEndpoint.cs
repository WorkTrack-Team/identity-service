using Identity.Api.Endpoints.Users.Requests;

namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Users.Queries.GetUser;

/// <summary>
/// API endpoint для получения пользователя по ID.
/// </summary>
internal sealed class GetUserEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<GetUserRequest, UserResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/users/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает пользователя по ID";
            s.Description = "Возвращает данные пользователя по указанному идентификатору";
            s.Responses[200] = "Пользователь найден";
            s.Responses[404] = "Пользователь не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(GetUserRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new GetUserQuery(request.Id);

        UserDto? result = await sender.Send(query, ct);

        if (result is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        UserResponseDto response = mapper.Map<UserResponseDto>(result);

        await Send.OkAsync(response, ct);
    }
}
