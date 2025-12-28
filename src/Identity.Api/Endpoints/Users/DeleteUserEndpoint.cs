namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Identity.Application.Features.Users.Commands.DeleteUser;
using Requests;

/// <summary>
/// API endpoint для удаления пользователя.
/// </summary>
internal sealed class DeleteUserEndpoint(ISender sender)
    : Endpoint<DeleteUserRequest>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Delete("/api/v1/users/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Удаляет пользователя";
            s.Description = "Выполняет мягкое удаление пользователя по указанному идентификатору";
            s.Responses[204] = "Пользователь успешно удален";
            s.Responses[404] = "Пользователь не найден";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(DeleteUserRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new DeleteUserCommand(request.Id);

        await sender.Send(command, ct);

        await Send.NoContentAsync(ct);
    }
}
