namespace Identity.Infrastructure.Keycloak;

using Domain.Entities;
using Domain.Interfaces;

/// <summary>
/// Null-объект для синхронизации пользователей (когда синхронизация не требуется).
/// </summary>
public sealed class NullUserSynchronizationService : IUserSynchronizationService
{
    /// <inheritdoc />
    public Task<string?> CreateUserAsync(User user, CancellationToken cancellationToken = default) =>
        Task.FromResult<string?>(null);

    /// <inheritdoc />
    public Task UpdateUserAsync(User user, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <inheritdoc />
    public Task DeleteUserAsync(string keycloakUserId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
