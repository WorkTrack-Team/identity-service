namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие деактивации пользователя.
/// </summary>
public sealed class UserDeactivatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие деактивации пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public UserDeactivatedEvent(Guid userId, Guid tenantId)
    {
        UserId = userId;
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
