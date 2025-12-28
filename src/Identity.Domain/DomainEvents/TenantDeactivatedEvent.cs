namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие деактивации арендатора.
/// </summary>
public sealed class TenantDeactivatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие деактивации арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public TenantDeactivatedEvent(Guid tenantId)
    {
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
