namespace Identity.Application.Features.Roles.Queries.ListRoles;

using Common.Models;
using DTOs;
using MediatR;

/// <summary>
/// Запрос для получения списка ролей с пагинацией.
/// </summary>
public sealed record ListRolesQuery(Guid TenantId, int PageNumber, int PageSize)
    : IRequest<PagedResult<RoleDto>>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListRolesQuery"/>.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public ListRolesQuery(Guid tenantId)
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
