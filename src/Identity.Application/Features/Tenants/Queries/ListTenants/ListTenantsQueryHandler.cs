namespace Identity.Application.Features.Tenants.Queries.ListTenants;

using Common.Models;
using Domain.Interfaces;
using DTOs;
using MapsterMapper;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения списка арендаторов.
/// </summary>
/// <param name="repository">Репозиторий арендаторов.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="metrics">Метрики.</param>
public sealed class ListTenantsQueryHandler(
    ITenantRepository repository,
    IMapper mapper,
    IWorkTrackMetrics metrics)
    : IRequestHandler<ListTenantsQuery, PagedResult<TenantDto>>
{
    /// <inheritdoc />
    public async Task<PagedResult<TenantDto>> Handle(ListTenantsQuery request, CancellationToken cancellationToken)
    {
        using IDisposable timer = metrics.RecordDuration("tenant.list.duration", new { operation = "list" });

        try
        {
            int totalCount = await repository.GetCountAsync(cancellationToken);
            IReadOnlyList<Domain.Entities.Tenant> tenants = await repository.GetPagedAsync(
                request.Skip,
                request.Take,
                cancellationToken);

            IReadOnlyList<TenantDto> tenantDtos = tenants
                .Select(mapper.Map<TenantDto>)
                .ToList();

            metrics.IncrementCounter("tenant.list", new { status = "success" });

            return new PagedResult<TenantDto>(
                tenantDtos,
                totalCount,
                request.PageNumber,
                request.PageSize);
        }
        catch (Exception)
        {
            metrics.IncrementCounter("tenant.list", new { status = "error" });
            throw;
        }
    }
}
