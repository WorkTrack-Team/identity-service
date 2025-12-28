using System.Net;

using WorkTrack.ServiceFoundation.Time;

namespace Identity.Infrastructure.Keycloak;

using Ardalis.GuardClauses;
using Models;

using Microsoft.Extensions.Options;
using Refit;
using Serilog;

/// <summary>
/// Сервис для работы с Keycloak.
/// </summary>
/// <param name="keycloakApi">Refit клиент для Keycloak API.</param>
/// <param name="dateTimeProvider">Провайдер времени.</param>
/// <param name="keycloakApiFactory">Фабрика для создания аутентифицированных API клиентов.</param>
/// <param name="options">Настройки Keycloak.</param>
/// <param name="logger">Логгер.</param>
public sealed class KeycloakService(
    IKeycloakApi keycloakApi,
    IDateTimeProvider dateTimeProvider,
    KeycloakApiFactory keycloakApiFactory,
    IOptions<KeycloakOptions> options,
    ILogger logger)
{
    private const int _tokenRefreshBufferMinutes = 5;
    private static readonly TimeSpan _tokenRefreshBuffer = TimeSpan.FromMinutes(_tokenRefreshBufferMinutes);
    private readonly Lock _tokenLock = new ();
    private string? _cachedAccessToken;
    private DateTime _tokenExpiresAt = DateTime.MinValue;

    /// <summary>
    /// Создает пользователя в Keycloak.
    /// </summary>
    /// <param name="username">Имя пользователя.</param>
    /// <param name="email">Email адрес.</param>
    /// <param name="firstName">Имя.</param>
    /// <param name="lastName">Фамилия.</param>
    /// <param name="temporaryPassword">Временный пароль (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Идентификатор созданного пользователя в Keycloak.</returns>
    public async Task<string> CreateUserAsync(
        string username,
        string email,
        string? firstName = null,
        string? lastName = null,
        string? temporaryPassword = null,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(username);
        Guard.Against.NullOrWhiteSpace(email);

        string accessToken = await GetAccessTokenAsync(cancellationToken);

        var request = new CreateKeycloakUserRequest
        {
            Username = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Enabled = true,
        };

        if (!string.IsNullOrWhiteSpace(temporaryPassword))
        {
            request.Credentials =
            [
                new KeycloakCredential
                {
                    Type = "password",
                    Value = temporaryPassword,
                    Temporary = true,
                },
            ];
        }

        IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

        HttpResponseMessage response = await apiWithAuth.CreateUserAsync(
            options.Value.Realm,
            request,
            $"Bearer {accessToken}",
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            string? location = response.Headers.Location?.ToString();
            if (!string.IsNullOrWhiteSpace(location))
            {
                string[] parts = location.Split('/');
                string userId = parts.Length > 0 ? parts[^1] : location;
                logger.Information("User created in Keycloak with ID: {UserId}", userId);
                return userId;
            }
        }

        string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        logger.Error("Failed to create user in Keycloak. Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
        throw new InvalidOperationException($"Failed to create user in Keycloak: {errorContent}");
    }

    /// <summary>
    /// Получает пользователя из Keycloak по идентификатору.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя в Keycloak.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные пользователя или null, если не найден.</returns>
    public async Task<KeycloakUser?> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(userId);

        try
        {
            string accessToken = await GetAccessTokenAsync(cancellationToken);

            IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

            KeycloakUser user = await apiWithAuth.GetUserAsync(
                options.Value.Realm,
                userId,
                $"Bearer {accessToken}",
                cancellationToken);

            return user;
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            logger.Warning(ex, "User {UserId} not found in Keycloak", userId);
            return null;
        }
    }

    /// <summary>
    /// Обновляет пользователя в Keycloak.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя в Keycloak.</param>
    /// <param name="email">Новый email (опционально).</param>
    /// <param name="firstName">Новое имя (опционально).</param>
    /// <param name="lastName">Новая фамилия (опционально).</param>
    /// <param name="enabled">Флаг активности (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    public async Task UpdateUserAsync(
        string userId,
        string? email = null,
        string? firstName = null,
        string? lastName = null,
        bool? enabled = null,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(userId);

        KeycloakUser? existingUser = await GetUserAsync(userId, cancellationToken);
        if (existingUser == null)
        {
            throw new InvalidOperationException($"User with ID '{userId}' not found in Keycloak.");
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            existingUser.Email = email;
        }

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            existingUser.FirstName = firstName;
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            existingUser.LastName = lastName;
        }

        if (enabled.HasValue)
        {
            existingUser.Enabled = enabled.Value;
        }

        string accessToken = await GetAccessTokenAsync(cancellationToken);

        IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

        HttpResponseMessage response = await apiWithAuth.UpdateUserAsync(
            options.Value.Realm,
            userId,
            existingUser,
            $"Bearer {accessToken}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.Error("Failed to update user in Keycloak. Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to update user in Keycloak: {errorContent}");
        }

        logger.Information("User {UserId} updated in Keycloak", userId);
    }

    /// <summary>
    /// Удаляет пользователя из Keycloak.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя в Keycloak.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    public async Task DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(userId);

        string accessToken = await GetAccessTokenAsync(cancellationToken);

        IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

        HttpResponseMessage response = await apiWithAuth.DeleteUserAsync(
            options.Value.Realm,
            userId,
            $"Bearer {accessToken}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.Error("Failed to delete user in Keycloak. Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to delete user in Keycloak: {errorContent}");
        }

        logger.Information("User {UserId} deleted from Keycloak", userId);
    }

    /// <summary>
    /// Создает новый realm в Keycloak.
    /// </summary>
    /// <param name="realmName">Имя нового realm (должно быть уникальным).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    /// <remarks>
    /// Для создания realm требуется токен с правами create-realm из master realm.
    /// Убедитесь, что настроен master realm клиент с соответствующими правами.
    /// </remarks>
    public async Task CreateRealmAsync(string realmName, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(realmName);

        // Для создания realm нужен токен из master realm
        // Используем master realm для получения токена (если настроено отдельно)
        // Пока используем тот же токен, что и для обычных операций
        // В production нужно добавить отдельные настройки для master realm клиента
        string accessToken = await GetAccessTokenAsync(cancellationToken);

        var request = new CreateKeycloakRealmRequest
        {
            Realm = realmName,
            Enabled = true,
        };

        IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

        HttpResponseMessage response = await apiWithAuth.CreateRealmAsync(
            request,
            $"Bearer {accessToken}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.Error("Failed to create realm in Keycloak. Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to create realm '{realmName}' in Keycloak: {errorContent}");
        }

        logger.Information("Realm {RealmName} created in Keycloak", realmName);
    }

    /// <summary>
    /// Ищет пользователя по email в Keycloak.
    /// </summary>
    /// <param name="email">Email адрес для поиска.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Пользователь или null, если не найден.</returns>
    public async Task<KeycloakUser?> FindUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(email);

        try
        {
            string accessToken = await GetAccessTokenAsync(cancellationToken);

            IKeycloakApi apiWithAuth = keycloakApiFactory.CreateAuthenticatedApi(accessToken);

            List<KeycloakUser> users = await apiWithAuth.SearchUsersByEmailAsync(
                options.Value.Realm,
                email,
                $"Bearer {accessToken}",
                cancellationToken);

            return users.FirstOrDefault();
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            logger.Warning(ex, "User with email {Email} not found in Keycloak", email);
            return null;
        }
    }

    /// <summary>
    /// Выполняет выход пользователя из Keycloak (logout).
    /// </summary>
    /// <param name="refreshToken">Refresh token пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(refreshToken);

        using HttpClient httpClient = new ();
        var formData = new List<KeyValuePair<string, string>>
        {
            new ("client_id", options.Value.ClientId),
            new ("client_secret", options.Value.ClientSecret ?? string.Empty),
            new ("refresh_token", refreshToken),
        };

        using var formContent = new FormUrlEncodedContent(formData);
        var logoutUrl = new Uri($"{options.Value.BaseUrl}/realms/{options.Value.Realm}/protocol/openid-connect/logout");

        HttpResponseMessage response = await httpClient.PostAsync(logoutUrl, formContent, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.Warning("Failed to logout user from Keycloak. Status: {StatusCode}, Error: {Error}", response.StatusCode, errorContent);
            // Не выбрасываем исключение, так как logout может быть выполнен даже если токен уже невалиден
        }
        else
        {
            logger.Information("User logged out from Keycloak successfully");
        }
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        DateTime now = dateTimeProvider.UtcNow;
        string? cachedToken = _cachedAccessToken;
        DateTime expiresAt = _tokenExpiresAt;

        // Проверяем, есть ли валидный кэшированный токен (double-check locking pattern)
        // Проверяем, что expiresAt не равен MinValue перед вычитанием
        if (expiresAt != DateTime.MinValue && !string.IsNullOrWhiteSpace(cachedToken))
        {
            DateTime refreshThreshold = expiresAt.Subtract(_tokenRefreshBuffer);
            if (now < refreshThreshold)
            {
                return cachedToken;
            }
        }

        // Thread-safe получение нового токена
        lock (_tokenLock)
        {
            // Повторная проверка после получения блокировки (double-check locking)
            if (_tokenExpiresAt != DateTime.MinValue && !string.IsNullOrWhiteSpace(_cachedAccessToken))
            {
                DateTime threshold = _tokenExpiresAt.Subtract(_tokenRefreshBuffer);
                if (dateTimeProvider.UtcNow < threshold)
                {
                    return _cachedAccessToken;
                }
            }
        }

        // Получаем новый токен вне блокировки (async операция)
        KeycloakTokenResponse tokenResponse = await keycloakApi.GetTokenAsync(
            options.Value.Realm,
            options.Value.ClientId,
            options.Value.ClientSecret,
            "client_credentials",
            cancellationToken);

        if (string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
        {
            throw new InvalidOperationException("Failed to obtain access token from Keycloak");
        }

        // Обновляем кэш в блокировке
        lock (_tokenLock)
        {
            _cachedAccessToken = tokenResponse.AccessToken;
            _tokenExpiresAt = dateTimeProvider.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
        }

        logger.Debug("Obtained new access token from Keycloak, expires in {ExpiresIn} seconds", tokenResponse.ExpiresIn);

        return tokenResponse.AccessToken;
    }
}
