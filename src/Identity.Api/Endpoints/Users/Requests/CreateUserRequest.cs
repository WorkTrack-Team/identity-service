namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на создание пользователя.
/// </summary>
internal sealed record CreateUserRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Email адрес пользователя.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Имя пользователя.
    /// </summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>
    /// Идентификатор пользователя в Keycloak (опционально).
    /// </summary>
    public string? KeycloakUserId { get; init; }
}
