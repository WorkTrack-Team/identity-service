namespace Identity.Api.Endpoints.RBAC;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Identity.Application.Features.RBAC.Queries.SimulatePermissions;
using Domain.Authorization;

/// <summary>
/// API endpoint для симуляции разрешений.
/// </summary>
internal sealed class SimulatePermissionsEndpoint(ISender sender)
    : Endpoint<SimulatePermissionsRequest, SimulatePermissionsResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Post("/api/v2/rbac/simulate");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Симулирует проверку разрешений";
            s.Description = "Проверяет разрешения для указанного пользователя или ролей без реального выполнения операции";
            s.Responses[200] = "Симуляция успешно выполнена";
            s.Responses[400] = "Некорректные данные запроса";
            s.Responses[404] = "Пользователь или роль не найдены";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(SimulatePermissionsRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new SimulatePermissionsQuery(
            request.UserId,
            request.RoleIds,
            request.TenantId,
            request.Permissions);

        SimulationResult result = await sender.Send(query, ct);

        SimulatePermissionsResponse response = new (
            result.HasPermission,
            result.Explanations,
            result.AllUserPermissions);

        await Send.OkAsync(response, ct);
    }
}

/// <summary>
/// Запрос для симуляции разрешений.
/// </summary>
internal sealed record SimulatePermissionsRequest
{
    /// <summary>
    /// Получает или задает идентификатор пользователя (опционально, если указаны RoleIds).
    /// </summary>
    public Guid? UserId { get; init; }

    /// <summary>
    /// Получает или задает идентификаторы ролей (опционально, если указан UserId).
    /// </summary>
    public IEnumerable<Guid>? RoleIds { get; init; }

    /// <summary>
    /// Получает или задает идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Получает или задает список разрешений для проверки.
    /// </summary>
    public IEnumerable<string> Permissions { get; init; } = [];
}

/// <summary>
/// Ответ с результатом симуляции.
/// </summary>
internal sealed record SimulatePermissionsResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="SimulatePermissionsResponse"/>.
    /// </summary>
    /// <param name="hasPermission">Словарь разрешений и результатов проверки.</param>
    /// <param name="explanations">Объяснения для каждого разрешения.</param>
    /// <param name="allUserPermissions">Все разрешения пользователя/ролей.</param>
    public SimulatePermissionsResponse(
        IReadOnlyDictionary<string, bool> hasPermission,
        IReadOnlyDictionary<string, string> explanations,
        IReadOnlyCollection<string> allUserPermissions)
    {
        HasPermission = hasPermission;
        Explanations = explanations;
        AllUserPermissions = allUserPermissions;
    }

    /// <summary>
    /// Получает словарь разрешений и результатов проверки.
    /// </summary>
    public IReadOnlyDictionary<string, bool> HasPermission { get; }

    /// <summary>
    /// Получает объяснения для каждого разрешения.
    /// </summary>
    public IReadOnlyDictionary<string, string> Explanations { get; }

    /// <summary>
    /// Получает все разрешения пользователя/ролей.
    /// </summary>
    public IReadOnlyCollection<string> AllUserPermissions { get; }
}
