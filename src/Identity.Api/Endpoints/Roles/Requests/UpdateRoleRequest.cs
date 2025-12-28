namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на обновление роли.
/// </summary>
internal sealed record UpdateRoleRequest
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Новое название роли (опционально).
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Новое описание роли (опционально).
    /// </summary>
    public string? Description { get; init; }
}
