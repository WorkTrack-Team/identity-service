namespace Identity.Application.Features.Roles.Commands.RemovePermission;

using Ardalis.GuardClauses;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду удаления разрешения у роли.
/// </summary>
/// <param name="repository">Репозиторий для работы с ролями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class RemovePermissionFromRoleCommandHandler(
    IRoleRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<RemovePermissionFromRoleCommand, RoleDto>
{
    /// <inheritdoc />
    public async Task<RoleDto> Handle(RemovePermissionFromRoleCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.RoleId);
        Guard.Against.NullOrEmpty(request.PermissionId);

        using IDisposable timer = metrics.RecordDuration("role.removepermission.duration", new { operation = "remove_permission" });

        try
        {
            Role? role = await repository.GetByIdAsync(request.RoleId, cancellationToken);

            if (role is null)
            {
                metrics.IncrementCounter("role.removepermission", new { status = "error", reason = "role_not_found" });
                throw new InvalidOperationException($"Role with id '{request.RoleId}' not found.");
            }

            role.RemovePermission(request.PermissionId, dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("role.permission.removed", new { status = "success" });

            return mapper.Map<RoleDto>(role);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "remove_permission", entity = "Role" });
            metrics.IncrementCounter("role.permission.removed", new { status = "error" });
            throw;
        }
    }
}
