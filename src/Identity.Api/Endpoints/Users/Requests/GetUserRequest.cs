namespace Identity.Api.Endpoints.Users.Requests;

/// <summary>
/// Запрос на получение пользователя.
/// </summary>
internal sealed record GetUserRequest
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid Id { get; init; }
}
