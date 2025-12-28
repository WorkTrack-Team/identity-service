namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на удаление роли у пользователя.
/// </summary>
internal sealed record RemoveRoleRequest
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid RoleId { get; init; }
}
