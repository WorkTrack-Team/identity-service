namespace Identity.Domain.Interfaces;

using Entities;

/// <summary>
/// Репозиторий для работы с ролями.
/// </summary>
public interface IRoleRepository
{
    /// <summary>
    /// Добавляет новую роль.
    /// </summary>
    /// <param name="role">Роль для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(Role role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает роль по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор роли.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Роль или null, если не найдена.</returns>
    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование роли по имени в рамках tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название роли.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если роль существует, иначе false.</returns>
    Task<bool> ExistsByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает список ролей с пагинацией для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список ролей.</returns>
    Task<IReadOnlyList<Role>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество ролей для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество ролей.</returns>
    Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
