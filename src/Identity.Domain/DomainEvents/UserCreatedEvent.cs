namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие создания пользователя.
/// </summary>
public sealed class UserCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие создания пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес пользователя.</param>
    public UserCreatedEvent(Guid userId, Guid tenantId, string email)
    {
        UserId = userId;
        TenantId = tenantId;
        Email = email;
    }

    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Email адрес пользователя.
    /// </summary>
    public string Email { get; }
}
