namespace Identity.Domain.Interfaces;

using Entities;

/// <summary>
/// Репозиторий для работы с разрешениями.
/// </summary>
public interface IPermissionRepository
{
    /// <summary>
    /// Добавляет новое разрешение.
    /// </summary>
    /// <param name="permission">Разрешение для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(Permission permission, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает разрешение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор разрешения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Разрешение или null, если не найдено.</returns>
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование разрешения в рамках tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="resource">Ресурс.</param>
    /// <param name="action">Действие.</param>
    /// <param name="field">Поле (опционально).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если разрешение существует, иначе false.</returns>
    Task<bool> ExistsAsync(Guid tenantId, string resource, string action, string? field, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает список разрешений с пагинацией для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список разрешений.</returns>
    Task<IReadOnlyList<Permission>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество разрешений для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество разрешений.</returns>
    Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
