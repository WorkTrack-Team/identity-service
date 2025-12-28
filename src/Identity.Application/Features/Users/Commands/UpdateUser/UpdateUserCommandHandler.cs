using WorkTrack.Localization.Localization;

namespace Identity.Application.Features.Users.Commands.UpdateUser;

using Ardalis.GuardClauses;

using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Serilog;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду обновления пользователя.
/// </summary>
/// <param name="repository">Репозиторий для работы с пользователями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="userSynchronizationService">Сервис синхронизации пользователей с внешними системами.</param>
/// <param name="logger">Логгер.</param>
/// <param name="localizationProvider">Провайдер локализации.</param>
public sealed class UpdateUserCommandHandler(
    IUserRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IMapper mapper,
    IUserSynchronizationService userSynchronizationService,
    ILogger? logger = null,
    ILocalizationProvider? localizationProvider = null)
    : IRequestHandler<UpdateUserCommand, UserDto>
{
    /// <inheritdoc />
    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("user.update.duration", new { operation = "update" });

        User? user = null;
        try
        {
            user = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (user is null)
            {
                metrics.IncrementCounter("user.update", new { status = "error", reason = "not_found" });
                string message = localizationProvider?.GetString("Errors.UserNotFound", request.Id)
                    ?? $"User with id '{request.Id}' not found.";
                throw new InvalidOperationException(message);
            }

            if (!string.IsNullOrWhiteSpace(request.FirstName) || !string.IsNullOrWhiteSpace(request.LastName))
            {
                string firstName = request.FirstName ?? user.FirstName;
                string lastName = request.LastName ?? user.LastName;
                user.UpdateName(firstName, lastName, dateTimeProvider);
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                user.UpdateEmail(request.Email, dateTimeProvider);
            }

            // Синхронизируем с внешней системой
            await userSynchronizationService.UpdateUserAsync(user, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("user.updated", new { status = "success" });

            return mapper.Map<UserDto>(user);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "update", entity = "User" });
            metrics.IncrementCounter("user.updated", new { status = "error" });
            logger?.Error(ex, "Failed to update user {UserId} in tenant {TenantId}", request.Id, user?.TenantId);
            throw;
        }
    }
}
