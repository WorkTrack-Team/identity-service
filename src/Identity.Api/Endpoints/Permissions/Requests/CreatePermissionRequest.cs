namespace Identity.Api.Endpoints.Permissions.Requests;

/// <summary>
/// Запрос на создание разрешения.
/// </summary>
internal sealed record CreatePermissionRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Ресурс разрешения.
    /// </summary>
    public string Resource { get; init; } = string.Empty;

    /// <summary>
    /// Действие разрешения.
    /// </summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>
    /// Поле для field-level ACL (опционально).
    /// </summary>
    public string? Field { get; init; }

    /// <summary>
    /// Описание разрешения (опционально).
    /// </summary>
    public string? Description { get; init; }
}
