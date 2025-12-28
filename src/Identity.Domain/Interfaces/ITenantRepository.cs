namespace Identity.Domain.Interfaces;

using Entities;

/// <summary>
/// Репозиторий для работы с арендаторами.
/// </summary>
public interface ITenantRepository
{
    /// <summary>
    /// Добавляет нового арендатора.
    /// </summary>
    /// <param name="tenant">Арендатор для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает арендатора по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Арендатор или null, если не найден.</returns>
    Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование арендатора по slug.
    /// </summary>
    /// <param name="slug">Slug арендатора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если арендатор существует, иначе false.</returns>
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает список арендаторов с пагинацией.
    /// </summary>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список арендаторов.</returns>
    Task<IReadOnlyList<Tenant>> GetPagedAsync(int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество арендаторов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество арендаторов.</returns>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
}
