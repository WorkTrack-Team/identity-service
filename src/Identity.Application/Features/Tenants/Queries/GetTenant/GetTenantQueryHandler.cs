namespace Identity.Application.Features.Tenants.Queries.GetTenant;

using Ardalis.GuardClauses;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Interfaces;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обрабатывает запрос на получение арендатора по ID.
/// </summary>
/// <param name="repository">Репозиторий для работы с арендаторами.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class GetTenantQueryHandler(
    ITenantRepository repository,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<GetTenantQuery, TenantDto?>
{
    /// <inheritdoc />
    public async Task<TenantDto?> Handle(GetTenantQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("tenant.get.duration", new { operation = "get" });

        Domain.Entities.Tenant? tenant = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (tenant == null)
        {
            metrics.IncrementCounter("tenant.get", new { status = "not_found" });
            return null;
        }

        metrics.IncrementCounter("tenant.get", new { status = "success" });

        return mapper.Map<TenantDto>(tenant);
    }
}
