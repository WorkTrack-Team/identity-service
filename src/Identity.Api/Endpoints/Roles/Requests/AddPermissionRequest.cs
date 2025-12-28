namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на добавление разрешения роли.
/// </summary>
internal sealed record AddPermissionRequest
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid RoleId { get; init; }

    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid PermissionId { get; init; }
}
