namespace Identity.Infrastructure.Keycloak;

using Ardalis.GuardClauses;
using Domain.Entities;

using Serilog;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Сервис синхронизации пользователей с Keycloak.
/// </summary>
/// <param name="keycloakService">Сервис для работы с Keycloak.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="logger">Логгер.</param>
public sealed class KeycloakUserSynchronizationService(
    KeycloakService keycloakService,
    IWorkTrackMetrics metrics,
    ILogger logger)
    : Domain.Interfaces.IUserSynchronizationService
{
    /// <inheritdoc />
    public async Task<string?> CreateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(user);
        try
        {
            string keycloakUserId = await keycloakService.CreateUserAsync(
                user.Email,
                user.Email,
                user.FirstName,
                user.LastName,
                cancellationToken: cancellationToken);

            metrics.IncrementCounter("user.keycloak.created", new { status = "success" });
            logger.Information("User {UserId} synchronized with Keycloak: {KeycloakUserId}", user.Id, keycloakUserId);

            return keycloakUserId;
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "create_keycloak_user", entity = "User" });
            metrics.IncrementCounter("user.keycloak.created", new { status = "error" });
            logger.Warning(ex, "Failed to create user {UserId} in Keycloak, continuing with local user creation", user.Id);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(user);
        if (string.IsNullOrWhiteSpace(user.KeycloakUserId))
        {
            logger.Debug("User {UserId} has no Keycloak ID, skipping synchronization", user.Id);
            return;
        }

        try
        {
            await keycloakService.UpdateUserAsync(
                user.KeycloakUserId,
                user.Email,
                user.FirstName,
                user.LastName,
                user.IsActive,
                cancellationToken: cancellationToken);

            metrics.IncrementCounter("user.keycloak.updated", new { status = "success" });
            logger.Information("User {UserId} updated in Keycloak", user.Id);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "update_keycloak_user", entity = "User" });
            metrics.IncrementCounter("user.keycloak.updated", new { status = "error" });
            logger.Warning(ex, "Failed to update user {UserId} in Keycloak, continuing with local update", user.Id);
        }
    }

    /// <inheritdoc />
    public async Task DeleteUserAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        Guard.Against.NullOrWhiteSpace(keycloakUserId);
        try
        {
            await keycloakService.DeleteUserAsync(keycloakUserId, cancellationToken);
            metrics.IncrementCounter("user.keycloak.deleted", new { status = "success" });
            logger.Information("User deleted from Keycloak: {KeycloakUserId}", keycloakUserId);
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "delete_keycloak_user", entity = "User" });
            metrics.IncrementCounter("user.keycloak.deleted", new { status = "error" });
            logger.Warning(ex, "Failed to delete user {KeycloakUserId} in Keycloak, continuing with local deletion", keycloakUserId);
        }
    }
}
