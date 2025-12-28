namespace Identity.Application.Features.Roles.Commands.DeleteRole;

using Ardalis.GuardClauses;
using MediatR;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду удаления роли.
/// </summary>
/// <param name="repository">Репозиторий для работы с ролями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
public sealed class DeleteRoleCommandHandler(
    IRoleRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics)
    : IRequestHandler<DeleteRoleCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("role.delete.duration", new { operation = "delete" });

        try
        {
            Role? role = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (role is null)
            {
                metrics.IncrementCounter("role.delete", new { status = "error", reason = "not_found" });
                throw new InvalidOperationException($"Role with id '{request.Id}' not found.");
            }

            role.Delete(dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("role.deleted", new { status = "success" });
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "delete", entity = "Role" });
            metrics.IncrementCounter("role.deleted", new { status = "error" });
            throw;
        }
    }
}
