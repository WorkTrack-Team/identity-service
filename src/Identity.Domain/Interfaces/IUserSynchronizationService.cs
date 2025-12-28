namespace Identity.Domain.Interfaces;

using Entities;

/// <summary>
/// Сервис для синхронизации пользователей с внешними системами (например, Keycloak).
/// </summary>
public interface IUserSynchronizationService
{
    /// <summary>
    /// Создает пользователя во внешней системе.
    /// </summary>
    /// <param name="user">Пользователь для создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Идентификатор пользователя во внешней системе или null, если синхронизация недоступна.</returns>
    Task<string?> CreateUserAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет пользователя во внешней системе.
    /// </summary>
    /// <param name="user">Пользователь для обновления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task UpdateUserAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет пользователя из внешней системы.
    /// </summary>
    /// <param name="keycloakUserId">Идентификатор пользователя во внешней системе.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task DeleteUserAsync(string keycloakUserId, CancellationToken cancellationToken = default);
}
