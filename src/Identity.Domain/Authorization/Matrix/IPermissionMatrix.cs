namespace Identity.Domain.Authorization.Matrix;

/// <summary>
/// Матрица разрешений для кэширования и быстрого доступа к разрешениям пользователей.
/// </summary>
public interface IPermissionMatrix
{
    /// <summary>
    /// Получает все разрешения пользователя из кэша или БД.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Коллекция разрешений пользователя.</returns>
    Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Инвалидирует кэш разрешений для пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task InvalidateUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Инвалидирует кэш разрешений для всех пользователей с указанной ролью.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task InvalidateRolePermissionsAsync(
        Guid roleId,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Инвалидирует кэш разрешений для всех пользователей арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task InvalidateTenantPermissionsAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);
}
