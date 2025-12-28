namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие удаления арендатора.
/// </summary>
public sealed class TenantDeletedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие удаления арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public TenantDeletedEvent(Guid tenantId)
    {
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
