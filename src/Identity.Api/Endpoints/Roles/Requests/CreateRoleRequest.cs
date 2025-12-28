namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на создание роли.
/// </summary>
internal sealed record CreateRoleRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Название роли.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Описание роли (опционально).
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Флаг системной роли.
    /// </summary>
    public bool IsSystem { get; init; }
}
