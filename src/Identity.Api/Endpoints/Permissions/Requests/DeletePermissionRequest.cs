namespace Identity.Api.Endpoints.Permissions.Requests;

/// <summary>
/// Запрос на удаление разрешения.
/// </summary>
internal sealed record DeletePermissionRequest
{
    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid Id { get; init; }
}
