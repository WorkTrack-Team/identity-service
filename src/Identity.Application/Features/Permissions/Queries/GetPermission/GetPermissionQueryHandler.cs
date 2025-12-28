using Identity.Domain.Entities;

namespace Identity.Application.Features.Permissions.Queries.GetPermission;

using Ardalis.GuardClauses;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Interfaces;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обрабатывает запрос на получение разрешения по ID.
/// </summary>
/// <param name="repository">Репозиторий для работы с разрешениями.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class GetPermissionQueryHandler(
    IPermissionRepository repository,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<GetPermissionQuery, PermissionDto?>
{
    /// <inheritdoc />
    public async Task<PermissionDto?> Handle(GetPermissionQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("permission.get.duration", new { operation = "get" });

        Permission? permission = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (permission is null)
        {
            metrics.IncrementCounter("permission.get", new { status = "not_found" });
            return null;
        }

        metrics.IncrementCounter("permission.get", new { status = "success" });

        return mapper.Map<PermissionDto>(permission);
    }
}
