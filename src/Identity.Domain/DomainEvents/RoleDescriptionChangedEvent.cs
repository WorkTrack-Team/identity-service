namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие изменения описания роли.
/// </summary>
public sealed class RoleDescriptionChangedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие изменения описания роли.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="description">Новое описание роли.</param>
    public RoleDescriptionChangedEvent(Guid roleId, Guid tenantId, string? description)
    {
        RoleId = roleId;
        TenantId = tenantId;
        Description = description;
    }

    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid RoleId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Новое описание роли.
    /// </summary>
    public string? Description { get; }
}
