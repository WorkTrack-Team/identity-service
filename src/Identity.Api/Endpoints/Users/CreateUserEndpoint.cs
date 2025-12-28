namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;

using MediatR;
using Application.DTOs;
using Identity.Application.Features.Users.Commands.CreateUser;
using Requests;

/// <summary>
/// API endpoint для создания нового пользователя.
/// </summary>
internal sealed class CreateUserEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<CreateUserRequest, UserResponseDto>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v1/users");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Создает нового пользователя";
            s.Description = "Создает нового пользователя с указанными данными";
            s.Responses[201] = "Пользователь успешно создан";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Арендатор не найден";
            s.Responses[409] = "Пользователь с таким email уже существует";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(CreateUserRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var command = new CreateUserCommand(
            request.TenantId,
            request.Email,
            request.FirstName,
            request.LastName,
            request.KeycloakUserId);

        UserDto result = await sender.Send(command, ct);

        UserResponseDto response = mapper.Map<UserResponseDto>(result);

        await Send.CreatedAtAsync<GetUserEndpoint>(
            new { id = result.Id },
            response,
            cancellation: ct);
    }
}

/// <summary>
/// Ответ с данными пользователя.
/// </summary>
internal sealed record UserResponseDto
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Email адрес пользователя.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Имя пользователя.
    /// </summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>
    /// Идентификатор пользователя в Keycloak.
    /// </summary>
    public string? KeycloakUserId { get; init; }

    /// <summary>
    /// Флаг активности.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Список идентификаторов ролей.
    /// </summary>
    public List<Guid> RoleIds { get; init; } = [];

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
