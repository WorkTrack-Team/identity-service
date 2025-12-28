namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие изменения названия арендатора.
/// </summary>
public sealed class TenantNameChangedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие изменения названия арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Новое название арендатора.</param>
    public TenantNameChangedEvent(Guid tenantId, string name)
    {
        TenantId = tenantId;
        Name = name;
    }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Новое название арендатора.
    /// </summary>
    public string Name { get; }
}
