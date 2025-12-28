namespace Identity.Application.Features.Users.Commands.CreateUser;

using Ardalis.GuardClauses;
using Domain.Entities;
using Domain.Interfaces;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Реализация оркестратора для создания пользователя.
/// </summary>
/// <param name="tenantRepository">Репозиторий для работы с арендаторами.</param>
/// <param name="userRepository">Репозиторий для работы с пользователями.</param>
/// <param name="userSynchronizationService">Сервис синхронизации пользователей с внешними системами.</param>
/// <param name="dateTimeProvider">Провайдер текущего времени.</param>
public sealed class UserCreationOrchestrator(
    ITenantRepository tenantRepository,
    IUserRepository userRepository,
    IUserSynchronizationService userSynchronizationService,
    IDateTimeProvider dateTimeProvider)
    : IUserCreationOrchestrator
{
    /// <inheritdoc />
    public async Task<User> CreateUserAsync(
        Guid tenantId,
        string email,
        string firstName,
        string lastName,
        string? keycloakUserId,
        CancellationToken cancellationToken)
    {
        Guard.Against.NullOrEmpty(tenantId);
        Guard.Against.NullOrWhiteSpace(email);
        Guard.Against.NullOrWhiteSpace(firstName);
        Guard.Against.NullOrWhiteSpace(lastName);

        // Проверяем существование tenant
        Tenant? tenant = await tenantRepository.GetByIdAsync(tenantId, cancellationToken);
        if (tenant is null)
        {
            throw new InvalidOperationException($"Tenant with id '{tenantId}' not found.");
        }

        // Проверяем уникальность email в рамках tenant
        bool emailExists = await userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException($"User with email '{email}' already exists in tenant '{tenantId}'.");
        }

        // Создаем пользователя в локальной БД
        var user = new User(
            Guid.NewGuid(),
            tenantId,
            email,
            firstName,
            lastName,
            keycloakUserId,
            dateTimeProvider);

        // Синхронизируем с внешней системой, если KeycloakUserId не указан
        if (string.IsNullOrWhiteSpace(keycloakUserId))
        {
            string? syncedKeycloakUserId = await userSynchronizationService.CreateUserAsync(user, cancellationToken);
            if (!string.IsNullOrWhiteSpace(syncedKeycloakUserId))
            {
                user.SetKeycloakUserId(syncedKeycloakUserId);
            }
        }

        await userRepository.AddAsync(user, cancellationToken);

        return user;
    }
}
