namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие создания арендатора.
/// </summary>
public sealed class TenantCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие создания арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название арендатора.</param>
    /// <param name="slug">Slug арендатора.</param>
    public TenantCreatedEvent(Guid tenantId, string name, string slug)
    {
        TenantId = tenantId;
        Name = name;
        Slug = slug;
    }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Название арендатора.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Slug арендатора.
    /// </summary>
    public string Slug { get; }
}
