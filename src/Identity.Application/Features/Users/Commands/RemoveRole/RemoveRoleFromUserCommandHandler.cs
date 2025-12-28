namespace Identity.Application.Features.Users.Commands.RemoveRole;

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
/// Обрабатывает команду удаления роли у пользователя.
/// </summary>
/// <param name="userRepository">Репозиторий для работы с пользователями.</param>
/// <param name="roleRepository">Репозиторий для работы с ролями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class RemoveRoleFromUserCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<RemoveRoleFromUserCommand, UserDto>
{
    /// <inheritdoc />
    public async Task<UserDto> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.UserId);
        Guard.Against.NullOrEmpty(request.RoleId);

        using IDisposable timer = metrics.RecordDuration("user.removerole.duration", new { operation = "remove_role" });

        try
        {
            User? user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                metrics.IncrementCounter("user.removerole", new { status = "error", reason = "user_not_found" });
                throw new InvalidOperationException($"User with id '{request.UserId}' not found.");
            }

            Role? role = await roleRepository.GetByIdAsync(request.RoleId, cancellationToken);

            if (role is null)
            {
                metrics.IncrementCounter("user.removerole", new { status = "error", reason = "role_not_found" });
                throw new InvalidOperationException($"Role with id '{request.RoleId}' not found.");
            }

            user.RemoveRole(request.RoleId, dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("user.role.removed", new { status = "success" });

            return mapper.Map<UserDto>(user);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "remove_role", entity = "User" });
            metrics.IncrementCounter("user.role.removed", new { status = "error" });
            throw;
        }
    }
}
