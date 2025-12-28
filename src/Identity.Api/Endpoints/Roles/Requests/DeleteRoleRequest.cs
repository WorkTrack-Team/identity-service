namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на удаление роли.
/// </summary>
internal sealed record DeleteRoleRequest
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid Id { get; init; }
}
