namespace Identity.Infrastructure.Keycloak;

using System.Net.Http;
using Refit;
using Models;

/// <summary>
/// Интерфейс для работы с Keycloak Admin REST API через Refit.
/// </summary>
public interface IKeycloakApi
{
    /// <summary>
    /// Получает токен доступа для административного клиента.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="clientSecret">Секрет клиента.</param>
    /// <param name="grantType">Тип grant (обычно "client_credentials").</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ с токеном.</returns>
    [Post("/realms/{realm}/protocol/openid-connect/token")]
    Task<KeycloakTokenResponse> GetTokenAsync(
        [AliasAs("realm")] string realm,
        [AliasAs("client_id")] string clientId,
        [AliasAs("client_secret")] string clientSecret,
        [AliasAs("grant_type")] string grantType,
        CancellationToken ct = default);

    /// <summary>
    /// Создает нового пользователя в Keycloak.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="user">Данные пользователя.</param>
    /// <param name="authorization">Bearer token для авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ с идентификатором созданного пользователя.</returns>
    [Post("/admin/realms/{realm}/users")]
    Task<HttpResponseMessage> CreateUserAsync(
        [AliasAs("realm")] string realm,
        [Body] CreateKeycloakUserRequest user,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);

    /// <summary>
    /// Получает пользователя по идентификатору.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="authorization">Bearer token для авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Данные пользователя.</returns>
    [Get("/admin/realms/{realm}/users/{userId}")]
    Task<KeycloakUser> GetUserAsync(
        [AliasAs("realm")] string realm,
        [AliasAs("userId")] string userId,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);

    /// <summary>
    /// Обновляет пользователя в Keycloak.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="user">Обновленные данные пользователя.</param>
    /// <param name="authorization">Bearer token для авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ операции.</returns>
    [Put("/admin/realms/{realm}/users/{userId}")]
    Task<HttpResponseMessage> UpdateUserAsync(
        [AliasAs("realm")] string realm,
        [AliasAs("userId")] string userId,
        [Body] KeycloakUser user,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);

    /// <summary>
    /// Удаляет пользователя из Keycloak.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="authorization">Bearer token для авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ операции.</returns>
    [Delete("/admin/realms/{realm}/users/{userId}")]
    Task<HttpResponseMessage> DeleteUserAsync(
        [AliasAs("realm")] string realm,
        [AliasAs("userId")] string userId,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);

    /// <summary>
    /// Ищет пользователей по email.
    /// </summary>
    /// <param name="realm">Название realm.</param>
    /// <param name="email">Email адрес для поиска.</param>
    /// <param name="authorization">Bearer token для авторизации.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Список найденных пользователей.</returns>
    [Get("/admin/realms/{realm}/users")]
    Task<List<KeycloakUser>> SearchUsersByEmailAsync(
        [AliasAs("realm")] string realm,
        [AliasAs("email")] string email,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);

    /// <summary>
    /// Создает новый realm в Keycloak.
    /// </summary>
    /// <param name="realm">Данные realm для создания.</param>
    /// <param name="authorization">Bearer token для авторизации (должен иметь права create-realm в master realm).</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Ответ операции.</returns>
    [Post("/admin/realms")]
    Task<HttpResponseMessage> CreateRealmAsync(
        [Body] CreateKeycloakRealmRequest realm,
        [Header("Authorization")] string authorization,
        CancellationToken ct = default);
}
