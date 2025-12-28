namespace Identity.Application.Features.Users.Queries.ListUsers;

using Common.Models;
using DTOs;
using MediatR;

/// <summary>
/// Запрос для получения списка пользователей с пагинацией.
/// </summary>
public sealed record ListUsersQuery(Guid TenantId, int PageNumber, int PageSize)
    : IRequest<PagedResult<UserDto>>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListUsersQuery"/>.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public ListUsersQuery(Guid tenantId)
        : this(tenantId, 1, 10)
    {
    }

    /// <summary>
    /// Получает смещение для пагинации.
    /// </summary>
    public int Skip => (PageNumber - 1) * PageSize;

    /// <summary>
    /// Получает количество элементов для взятия.
    /// </summary>
    public int Take => PageSize;
}
