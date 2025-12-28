namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на удаление разрешения у роли.
/// </summary>
internal sealed record RemovePermissionRequest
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
