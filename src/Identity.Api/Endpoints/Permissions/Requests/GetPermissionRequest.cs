namespace Identity.Api.Endpoints.Permissions.Requests;

/// <summary>
/// Запрос для получения разрешения по ID.
/// </summary>
internal sealed record GetPermissionRequest
{
    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid Id { get; init; }
}
