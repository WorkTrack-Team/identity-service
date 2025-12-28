namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на удаление пользователя.
/// </summary>
internal sealed record DeleteUserRequest
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid Id { get; init; }
}
