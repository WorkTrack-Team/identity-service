namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на обновление пользователя.
/// </summary>
internal sealed record UpdateUserRequest
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Новое имя пользователя (опционально).
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// Новая фамилия пользователя (опционально).
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// Новый email адрес (опционально).
    /// </summary>
    public string? Email { get; init; }
}
