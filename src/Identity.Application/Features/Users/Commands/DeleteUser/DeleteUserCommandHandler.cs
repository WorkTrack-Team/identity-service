using WorkTrack.Localization.Localization;

namespace Identity.Application.Features.Users.Commands.DeleteUser;

using Ardalis.GuardClauses;
using Domain.Interfaces;
using MediatR;
using Domain.Entities;

using WorkTrack.Data.UnitOfWork;
using WorkTrack.Monitoring.Metrics;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Обрабатывает команду удаления пользователя.
/// </summary>
/// <param name="repository">Репозиторий для работы с пользователями.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="userSynchronizationService">Сервис синхронизации пользователей с внешними системами.</param>
/// <param name="localizationProvider">Провайдер локализации.</param>
public sealed class DeleteUserCommandHandler(
    IUserRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider,
    IWorkTrackMetrics metrics,
    IUserSynchronizationService userSynchronizationService,
    ILocalizationProvider? localizationProvider = null)
    : IRequestHandler<DeleteUserCommand>
{
    /// <inheritdoc />
    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("user.delete.duration", new { operation = "delete" });

        try
        {
            User? user = await repository.GetByIdAsync(request.Id, cancellationToken);

            if (user is null)
            {
                metrics.IncrementCounter("user.delete", new { status = "error", reason = "not_found" });
                string message = localizationProvider?.GetString("Errors.UserNotFound", request.Id)
                    ?? $"User with id '{request.Id}' not found.";
                throw new InvalidOperationException(message);
            }

            // Сохраняем Keycloak ID перед удалением
            string? keycloakUserId = user.KeycloakUserId;

            user.Delete(dateTimeProvider);

            // Удаляем из внешней системы
            if (!string.IsNullOrWhiteSpace(keycloakUserId))
            {
                await userSynchronizationService.DeleteUserAsync(keycloakUserId, cancellationToken);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            metrics.IncrementCounter("user.deleted", new { status = "success" });
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "delete", entity = "User" });
            metrics.IncrementCounter("user.deleted", new { status = "error" });
            throw;
        }
    }
}
