namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие создания роли.
/// </summary>
public sealed class RoleCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие создания роли.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название роли.</param>
    /// <param name="isSystem">Флаг системной роли.</param>
    public RoleCreatedEvent(Guid roleId, Guid tenantId, string name, bool isSystem)
    {
        RoleId = roleId;
        TenantId = tenantId;
        Name = name;
        IsSystem = isSystem;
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
    /// Название роли.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Флаг системной роли.
    /// </summary>
    public bool IsSystem { get; }
}
