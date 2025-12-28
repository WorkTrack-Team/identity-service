namespace Identity.Api.Endpoints.Roles.Requests;

/// <summary>
/// Запрос на получение роли.
/// </summary>
internal sealed record GetRoleRequest
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid Id { get; init; }
}
