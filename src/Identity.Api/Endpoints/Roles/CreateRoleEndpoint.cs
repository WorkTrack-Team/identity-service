namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Roles.Commands.CreateRole;
using Requests;

/// <summary>
/// API endpoint для создания новой роли.
/// </summary>
internal sealed class CreateRoleEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<CreateRoleRequest, RoleResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/roles");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Создает новую роль";
            s.Description = "Создает новую роль с указанными данными";
            s.Responses[201] = "Роль успешно создана";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Арендатор не найден";
            s.Responses[409] = "Роль с таким именем уже существует";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(CreateRoleRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new CreateRoleCommand(
            request.TenantId,
            request.Name,
            request.Description,
            request.IsSystem);

        RoleDto result = await sender.Send(command, ct);

        RoleResponseDto response = mapper.Map<RoleResponseDto>(result);

        await Send.CreatedAtAsync<GetRoleEndpoint>(
            new { id = result.Id },
            response,
            cancellation: ct);
    }
}

/// <summary>
/// Ответ с данными роли.
/// </summary>
internal sealed record RoleResponseDto
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Название роли.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Описание роли.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Флаг системной роли.
    /// </summary>
    public bool IsSystem { get; init; }

    /// <summary>
    /// Список идентификаторов разрешений.
    /// </summary>
    public List<Guid> PermissionIds { get; init; } = [];

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>
    /// Идентификатор создателя.
    /// </summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>
    /// Идентификатор обновителя.
    /// </summary>
    public Guid? UpdatedBy { get; init; }
}
