namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие изменения названия роли.
/// </summary>
public sealed class RoleNameChangedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие изменения названия роли.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Новое название роли.</param>
    public RoleNameChangedEvent(Guid roleId, Guid tenantId, string name)
    {
        RoleId = roleId;
        TenantId = tenantId;
        Name = name;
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
    /// Новое название роли.
    /// </summary>
    public string Name { get; }
}
