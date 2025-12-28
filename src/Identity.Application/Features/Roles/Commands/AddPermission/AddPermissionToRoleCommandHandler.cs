namespace Identity.Application.Features.Roles.Commands.AddPermission;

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
/// Обрабатывает команду добавления разрешения роли.
/// </summary>
/// <param name="roleRepository">Репозиторий для работы с ролями.</param>
/// <param name="permissionRepository">Репозиторий для работы с разрешениями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class AddPermissionToRoleCommandHandler(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<AddPermissionToRoleCommand, RoleDto>
{
    /// <inheritdoc />
    public async Task<RoleDto> Handle(AddPermissionToRoleCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.RoleId);
        Guard.Against.NullOrEmpty(request.PermissionId);

        using IDisposable timer = metrics.RecordDuration("role.addpermission.duration", new { operation = "add_permission" });

        try
        {
            Role? role = await roleRepository.GetByIdAsync(request.RoleId, cancellationToken);

            if (role is null)
            {
                metrics.IncrementCounter("role.addpermission", new { status = "error", reason = "role_not_found" });
                throw new InvalidOperationException($"Role with id '{request.RoleId}' not found.");
            }

            Permission? permission = await permissionRepository.GetByIdAsync(request.PermissionId, cancellationToken);

            if (permission is null)
            {
                metrics.IncrementCounter("role.addpermission", new { status = "error", reason = "permission_not_found" });
                throw new InvalidOperationException($"Permission with id '{request.PermissionId}' not found.");
            }

            // Проверяем, что permission принадлежит тому же tenant
            if (permission.TenantId != role.TenantId)
            {
                metrics.IncrementCounter("role.addpermission", new { status = "error", reason = "tenant_mismatch" });
                throw new InvalidOperationException($"Permission and role must belong to the same tenant.");
            }

            role.AddPermission(request.PermissionId, dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("role.permission.added", new { status = "success" });

            return mapper.Map<RoleDto>(role);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "add_permission", entity = "Role" });
            metrics.IncrementCounter("role.permission.added", new { status = "error" });
            throw;
        }
    }
}
