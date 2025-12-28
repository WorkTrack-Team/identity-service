namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на назначение роли пользователю.
/// </summary>
internal sealed record AssignRoleRequest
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
