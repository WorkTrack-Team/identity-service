namespace Identity.Application.Features.Permissions.Queries.ListPermissions;

using Common.Models;
using DTOs;
using MediatR;

/// <summary>
/// Запрос для получения списка разрешений с пагинацией.
/// </summary>
public sealed record ListPermissionsQuery(Guid TenantId, int PageNumber, int PageSize)
    : IRequest<PagedResult<PermissionDto>>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListPermissionsQuery"/>.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public ListPermissionsQuery(Guid tenantId)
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
