namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие активации арендатора.
/// </summary>
public sealed class TenantActivatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие активации арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public TenantActivatedEvent(Guid tenantId)
    {
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
