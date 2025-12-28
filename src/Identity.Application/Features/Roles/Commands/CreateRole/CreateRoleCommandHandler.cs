namespace Identity.Application.Features.Roles.Commands.CreateRole;

using Ardalis.GuardClauses;
using Mapster;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Contracts.Events;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду создания новой роли.
/// </summary>
/// <param name="roleRepository">Репозиторий для работы с ролями.</param>
/// <param name="tenantRepository">Репозиторий для работы с арендаторами.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="eventPublisher">Публикатор интеграционных событий.</param>
public sealed class CreateRoleCommandHandler(
    IRoleRepository roleRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper,
    IIntegrationEventPublisher eventPublisher)
    : IRequestHandler<CreateRoleCommand, RoleDto>
{
    /// <inheritdoc />
    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.TenantId);
        Guard.Against.NullOrWhiteSpace(request.Name);

        using IDisposable timer = metrics.RecordDuration("role.create.duration", new { operation = "create" });

        try
        {
            // Проверяем существование tenant
            Tenant? tenant = await tenantRepository.GetByIdAsync(request.TenantId, cancellationToken);

            if (tenant is null)
            {
                metrics.IncrementCounter("role.create", new { status = "error", reason = "tenant_not_found" });
                throw new InvalidOperationException($"Tenant with id '{request.TenantId}' not found.");
            }

            // Проверяем уникальность имени роли в рамках tenant
            bool nameExists = await roleRepository.ExistsByNameAsync(request.TenantId, request.Name, cancellationToken);

            if (nameExists)
            {
                metrics.IncrementCounter("role.create", new { status = "error", reason = "name_exists" });
                throw new InvalidOperationException($"Role with name '{request.Name}' already exists in tenant '{request.TenantId}'.");
            }

            var role = new Role(
                Guid.NewGuid(),
                request.TenantId,
                request.Name,
                request.Description,
                request.IsSystem,
                dateTimeProvider);

            await roleRepository.AddAsync(role, cancellationToken);

            // Публикуем интеграционное событие в рамках транзакции (Outbox pattern)
            // Используем Mapster для маппинга из доменной сущности в интеграционное событие
            var integrationEvent = role.Adapt<RoleCreatedIntegrationEvent>();
            await eventPublisher.PublishAsync(integrationEvent, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("role.created", new { status = "success" });

            return mapper.Map<RoleDto>(role);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "create", entity = "Role" });
            metrics.IncrementCounter("role.created", new { status = "error" });
            throw;
        }
    }
}
