namespace Identity.Application.Features.Roles.Commands.UpdateRole;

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
/// Обрабатывает команду обновления роли.
/// </summary>
/// <param name="repository">Репозиторий для работы с ролями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class UpdateRoleCommandHandler(
    IRoleRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<UpdateRoleCommand, RoleDto>
{
    /// <inheritdoc />
    public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("role.update.duration", new { operation = "update" });

        try
        {
            Role? role = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (role is null)
            {
                metrics.IncrementCounter("role.update", new { status = "error", reason = "not_found" });
                throw new InvalidOperationException($"Role with id '{request.Id}' not found.");
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                role.UpdateName(request.Name, dateTimeProvider);
            }

            if (request.Description != null)
            {
                role.UpdateDescription(request.Description, dateTimeProvider);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("role.updated", new { status = "success" });

            return mapper.Map<RoleDto>(role);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "update", entity = "Role" });
            metrics.IncrementCounter("role.updated", new { status = "error" });
            throw;
        }
    }
}
