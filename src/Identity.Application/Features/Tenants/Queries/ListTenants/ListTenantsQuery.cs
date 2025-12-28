namespace Identity.Application.Features.Tenants.Queries.ListTenants;

using Common.Models;
using DTOs;
using MediatR;

/// <summary>
/// Запрос для получения списка арендаторов с пагинацией.
/// </summary>
public sealed record ListTenantsQuery(int PageNumber, int PageSize)
    : IRequest<PagedResult<TenantDto>>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListTenantsQuery"/>.
    /// </summary>
    public ListTenantsQuery()
        : this(1, 10)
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
