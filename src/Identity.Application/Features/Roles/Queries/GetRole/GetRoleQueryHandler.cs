namespace Identity.Application.Features.Roles.Queries.GetRole;

using Ardalis.GuardClauses;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обрабатывает запрос на получение роли по ID.
/// </summary>
/// <param name="repository">Репозиторий для работы с ролями.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class GetRoleQueryHandler(
    IRoleRepository repository,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<GetRoleQuery, RoleDto?>
{
    /// <inheritdoc />
    public async Task<RoleDto?> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("role.get.duration", new { operation = "get" });

        Role? role = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (role == null)
        {
            metrics.IncrementCounter("role.get", new { status = "not_found" });
            return null;
        }

        metrics.IncrementCounter("role.get", new { status = "success" });

        return mapper.Map<RoleDto>(role);
    }
}
