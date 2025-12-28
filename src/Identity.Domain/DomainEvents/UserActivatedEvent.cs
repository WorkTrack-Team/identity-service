namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие активации пользователя.
/// </summary>
public sealed class UserActivatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие активации.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public UserActivatedEvent(Guid userId, Guid tenantId)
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
