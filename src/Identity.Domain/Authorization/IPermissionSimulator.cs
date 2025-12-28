namespace Identity.Domain.Authorization;

/// <summary>
/// Симулятор разрешений для проверки доступа без реального пользователя.
/// </summary>
public interface IPermissionSimulator
{
    /// <summary>
    /// Симулирует проверку разрешений для пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permissions">Разрешения для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат симуляции с проверенными разрешениями и объяснениями.</returns>
    Task<SimulationResult> SimulateByUserIdAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Симулирует проверку разрешений для набора ролей.
    /// </summary>
    /// <param name="roleIds">Идентификаторы ролей.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permissions">Разрешения для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат симуляции с проверенными разрешениями и объяснениями.</returns>
    Task<SimulationResult> SimulateByRoleIdsAsync(
        IEnumerable<Guid> roleIds,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Результат симуляции разрешений.
/// </summary>
public sealed class SimulationResult
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="SimulationResult"/>.
    /// </summary>
    /// <param name="hasPermission">Словарь разрешений и результатов проверки.</param>
    /// <param name="explanations">Объяснения для каждого разрешения.</param>
    /// <param name="allUserPermissions">Все разрешения пользователя/ролей.</param>
    public SimulationResult(
        IReadOnlyDictionary<string, bool> hasPermission,
        IReadOnlyDictionary<string, string> explanations,
        IReadOnlyCollection<string> allUserPermissions)
    {
        HasPermission = hasPermission;
        Explanations = explanations;
        AllUserPermissions = allUserPermissions;
    }

    /// <summary>
    /// Получает словарь разрешений и результатов проверки.
    /// </summary>
    public IReadOnlyDictionary<string, bool> HasPermission { get; }

    /// <summary>
    /// Получает объяснения для каждого разрешения.
    /// </summary>
    public IReadOnlyDictionary<string, string> Explanations { get; }

    /// <summary>
    /// Получает все разрешения пользователя/ролей.
    /// </summary>
    public IReadOnlyCollection<string> AllUserPermissions { get; }
}
