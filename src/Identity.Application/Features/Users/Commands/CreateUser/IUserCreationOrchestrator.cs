namespace Identity.Application.Features.Users.Commands.CreateUser;

using Domain.Entities;

/// <summary>
/// Оркестратор для координации создания пользователя.
/// </summary>
public interface IUserCreationOrchestrator
{
    /// <summary>
    /// Создает пользователя с полной координацией всех необходимых операций.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес пользователя.</param>
    /// <param name="firstName">Имя пользователя.</param>
    /// <param name="lastName">Фамилия пользователя.</param>
    /// <param name="keycloakUserId">Идентификатор пользователя в Keycloak (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Созданный пользователь.</returns>
    Task<User> CreateUserAsync(
        Guid tenantId,
        string email,
        string firstName,
        string lastName,
        string? keycloakUserId,
        CancellationToken cancellationToken);
}
