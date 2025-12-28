namespace Identity.Application.Features.Permissions.Commands.CreatePermission;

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
/// Обрабатывает команду создания нового разрешения.
/// </summary>
/// <param name="permissionRepository">Репозиторий для работы с разрешениями.</param>
/// <param name="tenantRepository">Репозиторий для работы с арендаторами.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class CreatePermissionCommandHandler(
    IPermissionRepository permissionRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    /// <inheritdoc />
    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.TenantId);
        Guard.Against.NullOrWhiteSpace(request.Resource);
        Guard.Against.NullOrWhiteSpace(request.Action);

        using IDisposable timer = metrics.RecordDuration("permission.create.duration", new { operation = "create" });

        try
        {
            // Проверяем существование tenant
            Tenant? tenant = await tenantRepository.GetByIdAsync(request.TenantId, cancellationToken);

            if (tenant is null)
            {
                metrics.IncrementCounter("permission.create", new { status = "error", reason = "tenant_not_found" });
                throw new InvalidOperationException($"Tenant with id '{request.TenantId}' not found.");
            }

            // Проверяем уникальность разрешения в рамках tenant
            bool permissionExists = await permissionRepository.ExistsAsync(
                request.TenantId,
                request.Resource,
                request.Action,
                request.Field,
                cancellationToken);

            if (permissionExists)
            {
                metrics.IncrementCounter("permission.create", new { status = "error", reason = "permission_exists" });
                throw new InvalidOperationException($"Permission '{request.Resource}.{request.Action}' already exists in tenant '{request.TenantId}'.");
            }

            var permission = new Permission(
                Guid.NewGuid(),
                request.TenantId,
                request.Resource,
                request.Action,
                request.Field,
                request.Description,
                dateTimeProvider);

            await permissionRepository.AddAsync(permission, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("permission.created", new { status = "success" });

            return mapper.Map<PermissionDto>(permission);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "create", entity = "Permission" });
            metrics.IncrementCounter("permission.created", new { status = "error" });
            throw;
        }
    }
}
