namespace Identity.Domain.Interfaces;

using Entities;

/// <summary>
/// Репозиторий для работы с пользователями.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Добавляет нового пользователя.
    /// </summary>
    /// <param name="user">Пользователь для добавления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    Task AddAsync(User user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает пользователя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Пользователь или null, если не найден.</returns>
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование пользователя по email в рамках tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>True, если пользователь существует, иначе false.</returns>
    Task<bool> ExistsByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает список пользователей с пагинацией для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="skip">Количество элементов для пропуска.</param>
    /// <param name="take">Количество элементов для взятия.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список пользователей.</returns>
    Task<IReadOnlyList<User>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает общее количество пользователей для указанного tenant.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Общее количество пользователей.</returns>
    Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает пользователя по email.
    /// </summary>
    /// <param name="email">Email пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Пользователь или null, если не найден.</returns>
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
}
