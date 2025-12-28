namespace Identity.Application.Features.Users.Commands.AssignRole;

using Ardalis.GuardClauses;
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
/// Обрабатывает команду назначения роли пользователю.
/// </summary>
/// <param name="userRepository">Репозиторий для работы с пользователями.</param>
/// <param name="roleRepository">Репозиторий для работы с ролями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="eventPublisher">Публикатор интеграционных событий.</param>
public sealed class AssignRoleToUserCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper,
    IIntegrationEventPublisher eventPublisher)
    : IRequestHandler<AssignRoleToUserCommand, UserDto>
{
    /// <inheritdoc />
    public async Task<UserDto> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.UserId);
        Guard.Against.NullOrEmpty(request.RoleId);

        using IDisposable timer = metrics.RecordDuration("user.assignrole.duration", new { operation = "assign_role" });

        try
        {
            User? user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                metrics.IncrementCounter("user.assignrole", new { status = "error", reason = "user_not_found" });
                throw new InvalidOperationException($"User with id '{request.UserId}' not found.");
            }

            Role? role = await roleRepository.GetByIdAsync(request.RoleId, cancellationToken);

            if (role == null)
            {
                metrics.IncrementCounter("user.assignrole", new { status = "error", reason = "role_not_found" });
                throw new InvalidOperationException($"Role with id '{request.RoleId}' not found.");
            }

            // Проверяем, что role принадлежит тому же tenant
            if (role.TenantId != user.TenantId)
            {
                metrics.IncrementCounter("user.assignrole", new { status = "error", reason = "tenant_mismatch" });
                throw new InvalidOperationException($"Role and user must belong to the same tenant.");
            }

            user.AssignRole(request.RoleId, dateTimeProvider);

            // Публикуем интеграционное событие в рамках транзакции (Outbox pattern)
            var integrationEvent = new UserRoleAssignedIntegrationEvent(
                user.Id,
                request.RoleId,
                user.TenantId,
                dateTimeProvider.UtcNow);

            await eventPublisher.PublishAsync(integrationEvent, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("user.role.assigned", new { status = "success" });

            return mapper.Map<UserDto>(user);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "assign_role", entity = "User" });
            metrics.IncrementCounter("user.role.assigned", new { status = "error" });
            throw;
        }
    }
}
