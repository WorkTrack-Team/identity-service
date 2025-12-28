namespace Identity.Application.Features.Roles.Queries.ListRoles;

using Common.Models;
using Domain.Interfaces;
using DTOs;
using MapsterMapper;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения списка ролей.
/// </summary>
/// <param name="repository">Репозиторий ролей.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="metrics">Метрики.</param>
public sealed class ListRolesQueryHandler(
    IRoleRepository repository,
    IMapper mapper,
    IWorkTrackMetrics metrics)
    : IRequestHandler<ListRolesQuery, PagedResult<RoleDto>>
{
    /// <inheritdoc />
    public async Task<PagedResult<RoleDto>> Handle(ListRolesQuery request, CancellationToken cancellationToken)
    {
        using IDisposable timer = metrics.RecordDuration("role.list.duration", new { operation = "list" });

        try
        {
            int totalCount = await repository.GetCountAsync(request.TenantId, cancellationToken);
            IReadOnlyList<Domain.Entities.Role> roles = await repository.GetPagedAsync(
                request.TenantId,
                request.Skip,
                request.Take,
                cancellationToken);

            IReadOnlyList<RoleDto> roleDtos = roles
                .Select(mapper.Map<RoleDto>)
                .ToList();

            metrics.IncrementCounter("role.list", new { status = "success" });

            return new PagedResult<RoleDto>(
                roleDtos,
                totalCount,
                request.PageNumber,
                request.PageSize);
        }
        catch (Exception)
        {
            metrics.IncrementCounter("role.list", new { status = "error" });
            throw;
        }
    }
}
