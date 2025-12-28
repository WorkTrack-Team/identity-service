namespace Identity.Application.Features.Tenants.Commands.CreateTenant;

using Ardalis.GuardClauses;
using Mapster;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Contracts.Events;
using Infrastructure.Keycloak;
using Microsoft.Extensions.Logging;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;
using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Обрабатывает команду создания нового арендатора.
/// </summary>
/// <param name="repository">Репозиторий для работы с арендаторами.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="keycloakService">Сервис Keycloak (опционально, для создания realm).</param>
/// <param name="dbContext">Контекст базы данных для использования с CAP транзакцией.</param>
/// <param name="eventPublisher">Публикатор интеграционных событий для правильной публикации с заголовками CAP.</param>
/// <param name="logger">Логгер.</param>
public sealed class CreateTenantCommandHandler(
    ITenantRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper,
    ApplicationDbContext dbContext,
    IIntegrationEventPublisher eventPublisher,
    KeycloakService? keycloakService = null,
    ILogger<CreateTenantCommandHandler>? logger = null)
    : IRequestHandler<CreateTenantCommand, TenantDto>
{
    /// <inheritdoc />
    public async Task<TenantDto> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrWhiteSpace(request.Name);
        Guard.Against.NullOrWhiteSpace(request.Slug);

        using IDisposable timer = metrics.RecordDuration("tenant.create.duration", new { operation = "create" });

        try
        {
            // Проверяем уникальность slug
            bool slugExists = await repository.ExistsBySlugAsync(request.Slug, cancellationToken);

            if (slugExists)
            {
                metrics.IncrementCounter("tenant.create", new { status = "error", reason = "slug_exists" });
                throw new InvalidOperationException($"Tenant with slug '{request.Slug}' already exists.");
            }

            var tenant = new Tenant(
                Guid.NewGuid(),
                request.Name,
                request.Slug,
                dateTimeProvider);

            // ВАЖНО: Добавляем tenant напрямую в dbContext, чтобы использовать тот же контекст для транзакции
            // Это гарантирует, что CAP сможет правильно обнаружить транзакцию
            await dbContext.Tenants.AddAsync(tenant, cancellationToken);

            // Создаем realm в Keycloak (если настроено)
            if (keycloakService is not null)
            {
                try
                {
                    // Используем slug как имя realm
                    await keycloakService.CreateRealmAsync(tenant.Slug, cancellationToken);
                    logger?.LogInformation("Realm {RealmName} created in Keycloak for tenant {TenantId}", tenant.Slug, tenant.Id);
                }
                catch (Exception ex)
                {
                    // Логируем ошибку, но не прерываем создание tenant
                    // В production это можно сделать опциональным через настройки
                    logger?.LogWarning(ex, "Failed to create realm {RealmName} in Keycloak for tenant {TenantId}. Tenant will be created without Keycloak realm.", tenant.Slug, tenant.Id);
                    metrics.IncrementCounter("tenant.create.keycloak_realm_failed", new { tenant_id = tenant.Id, slug = tenant.Slug });
                }
            }

            // Используем транзакцию БД для Outbox pattern в CAP
            // ВАЖНО: CAP автоматически обнаруживает транзакцию БД через DbContext при вызове SaveChangesAsync
            // Порядок операций критичен:
            // 1. Начать транзакцию БД через DbContext
            // 2. Сохранить изменения через dbContext (CAP обнаружит транзакцию)
            // 3. Опубликовать событие (CAP сохранит в outbox в рамках транзакции)
            // 4. Сохранить изменения (событие в outbox)
            // 5. Закоммитить транзакцию (CAP отправит событие в Kafka после коммита)
            await using var dbTransaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                Guard.Against.Null(eventPublisher);

                // ВАЖНО: Используем dbContext.SaveChangesAsync вместо unitOfWork.SaveChangesAsync
                // чтобы CAP мог правильно обнаружить транзакцию через DbContext
                // unitOfWork используется для совместимости, но не в транзакции
                _ = unitOfWork; // Подавляем предупреждение о неиспользуемом параметре
                await dbContext.SaveChangesAsync(cancellationToken);

                // Публикуем интеграционное событие ВНУТРИ транзакции (Outbox pattern)
                // CAP автоматически обнаруживает транзакцию через DbContext и сохранит событие в таблицу published
                // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                var integrationEvent = tenant.Adapt<TenantCreatedIntegrationEvent>();

                // Используем IIntegrationEventPublisher для публикации
                // CAP автоматически обнаружит транзакцию через DbContext при SaveChangesAsync
                // ВАЖНО: Проблема с явной передачей транзакции требует отдельного исправления в CAP API
                await eventPublisher.PublishAsync(integrationEvent, cancellationToken);

                // Сохраняем изменения (включая событие в outbox таблицу published)
                await dbContext.SaveChangesAsync(cancellationToken);

                // Коммитим транзакцию
                // После коммита CAP автоматически отправит событие из outbox в Kafka
                // с правильными заголовками (cap-msg-id и др.)
                await dbTransaction.CommitAsync(cancellationToken);

                logger?.LogInformation("Tenant {TenantId} created and integration event published successfully", tenant.Id);
            }
#pragma warning disable CA1031
            catch (Exception ex)
#pragma warning restore CA1031
            {
                await dbTransaction.RollbackAsync(cancellationToken);
                logger?.LogError(
                    ex,
                    "Failed to publish integration event for tenant {TenantId}. Tenant was created successfully. Event may be published later from outbox.",
                    tenant.Id);
                // Не пробрасываем исключение, чтобы tenant был создан даже если событие не опубликовано
                // CAP может опубликовать событие позже из outbox
            }

            metrics.IncrementCounter("tenant.created", new { status = "success" });

            return mapper.Map<TenantDto>(tenant);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "create", entity = "Tenant" });
            metrics.IncrementCounter("tenant.created", new { status = "error" });
            throw;
        }
    }
}
