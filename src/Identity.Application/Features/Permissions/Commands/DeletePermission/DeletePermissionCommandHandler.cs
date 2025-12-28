namespace Identity.Application.Features.Permissions.Commands.DeletePermission;

using Ardalis.GuardClauses;
using MediatR;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду удаления разрешения.
/// </summary>
/// <param name="repository">Репозиторий для работы с разрешениями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
public sealed class DeletePermissionCommandHandler(
    IPermissionRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics)
    : IRequestHandler<DeletePermissionCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("permission.delete.duration", new { operation = "delete" });

        try
        {
            Permission? permission = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (permission is null)
            {
                metrics.IncrementCounter("permission.delete", new { status = "error", reason = "not_found" });
                throw new InvalidOperationException($"Permission with id '{request.Id}' not found.");
            }

            permission.Delete(dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("permission.deleted", new { status = "success" });
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "delete", entity = "Permission" });
            metrics.IncrementCounter("permission.deleted", new { status = "error" });
            throw;
        }
    }
}
