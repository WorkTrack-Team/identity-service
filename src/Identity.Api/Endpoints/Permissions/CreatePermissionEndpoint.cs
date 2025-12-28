namespace Identity.Api.Endpoints.Permissions;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.DTOs;
using Identity.Application.Features.Permissions.Commands.CreatePermission;
using Requests;

/// <summary>
/// API endpoint для создания нового разрешения.
/// </summary>
internal sealed class CreatePermissionEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<CreatePermissionRequest, PermissionResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/permissions");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Создает новое разрешение";
            s.Description = "Создает новое разрешение с указанными данными";
            s.Responses[201] = "Разрешение успешно создано";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Арендатор не найден";
            s.Responses[409] = "Разрешение с такими параметрами уже существует";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(CreatePermissionRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new CreatePermissionCommand(
            request.TenantId,
            request.Resource,
            request.Action,
            request.Field,
            request.Description);

        PermissionDto result = await sender.Send(command, ct);

        PermissionResponseDto response = mapper.Map<PermissionResponseDto>(result);

        await Send.CreatedAtAsync<GetPermissionEndpoint>(
            new { id = result.Id },
            response,
            cancellation: ct);
    }
}
