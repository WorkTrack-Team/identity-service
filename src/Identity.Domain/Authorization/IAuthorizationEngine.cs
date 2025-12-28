namespace Identity.Domain.Authorization;

/// <summary>
/// Движок проверки доступа для Identity сервиса.
/// </summary>
public interface IAuthorizationEngine
{
    /// <summary>
    /// Проверяет, имеет ли пользователь указанное разрешение.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permission">Разрешение для проверки (формат: Resource.Action или Resource.Field.Action).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><c>true</c>, если пользователь имеет разрешение; иначе <c>false</c>.</returns>
    Task<bool> HasPermissionAsync(
        Guid userId,
        Guid tenantId,
        string permission,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, имеет ли пользователь хотя бы одно из указанных разрешений.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permissions">Коллекция разрешений для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><c>true</c>, если пользователь имеет хотя бы одно разрешение; иначе <c>false</c>.</returns>
    Task<bool> HasAnyPermissionAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, имеет ли пользователь все указанные разрешения.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permissions">Коллекция разрешений для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><c>true</c>, если пользователь имеет все разрешения; иначе <c>false</c>.</returns>
    Task<bool> HasAllPermissionsAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает все разрешения пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Коллекция разрешений пользователя.</returns>
    Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default);
}
