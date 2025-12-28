namespace Identity.Application.Features.Permissions.Queries.ListPermissions;

using Common.Models;
using Domain.Interfaces;
using DTOs;
using MapsterMapper;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения списка разрешений.
/// </summary>
/// <param name="repository">Репозиторий разрешений.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="metrics">Метрики.</param>
public sealed class ListPermissionsQueryHandler(
    IPermissionRepository repository,
    IMapper mapper,
    IWorkTrackMetrics metrics)
    : IRequestHandler<ListPermissionsQuery, PagedResult<PermissionDto>>
{
    /// <inheritdoc />
    public async Task<PagedResult<PermissionDto>> Handle(ListPermissionsQuery request, CancellationToken cancellationToken)
    {
        using IDisposable timer = metrics.RecordDuration("permission.list.duration", new { operation = "list" });

        try
        {
            int totalCount = await repository.GetCountAsync(request.TenantId, cancellationToken);
            IReadOnlyList<Domain.Entities.Permission> permissions = await repository.GetPagedAsync(
                request.TenantId,
                request.Skip,
                request.Take,
                cancellationToken);

            IReadOnlyList<PermissionDto> permissionDtos = permissions
                .Select(mapper.Map<PermissionDto>)
                .ToList();

            metrics.IncrementCounter("permission.list", new { status = "success" });

            return new PagedResult<PermissionDto>(
                permissionDtos,
                totalCount,
                request.PageNumber,
                request.PageSize);
        }
        catch (Exception)
        {
            metrics.IncrementCounter("permission.list", new { status = "error" });
            throw;
        }
    }
}
