namespace Identity.Application.Features.Tenants.Commands.DeleteTenant;

using Ardalis.GuardClauses;
using MediatR;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду удаления арендатора.
/// </summary>
/// <param name="repository">Репозиторий для работы с арендаторами.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
public sealed class DeleteTenantCommandHandler(
    ITenantRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics)
    : IRequestHandler<DeleteTenantCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeleteTenantCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("tenant.delete.duration", new { operation = "delete" });

        try
        {
            Tenant? tenant = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (tenant is null)
            {
                metrics.IncrementCounter("tenant.delete", new { status = "error", reason = "not_found" });
                throw new InvalidOperationException($"Tenant with id '{request.Id}' not found.");
            }

            tenant.Delete(dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("tenant.deleted", new { status = "success" });
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "delete", entity = "Tenant" });
            metrics.IncrementCounter("tenant.deleted", new { status = "error" });
            throw;
        }
    }
}
