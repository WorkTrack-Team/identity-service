namespace Identity.Application.Features.Tenants.Commands.UpdateTenant;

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
/// Обрабатывает команду обновления арендатора.
/// </summary>
/// <param name="repository">Репозиторий для работы с арендаторами.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class UpdateTenantCommandHandler(
    ITenantRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<UpdateTenantCommand, TenantDto>
{
    /// <inheritdoc />
    public async Task<TenantDto> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("tenant.update.duration", new { operation = "update" });

        try
        {
            Tenant? tenant = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (tenant is null)
            {
                metrics.IncrementCounter("tenant.update", new { status = "error", reason = "not_found" });
                throw new InvalidOperationException($"Tenant with id '{request.Id}' not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                tenant.UpdateName(request.Name, dateTimeProvider);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("tenant.updated", new { status = "success" });

            return mapper.Map<TenantDto>(tenant);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "update", entity = "Tenant" });
            metrics.IncrementCounter("tenant.updated", new { status = "error" });
            throw;
        }
    }
}
