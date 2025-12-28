namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие удаления роли.
/// </summary>
public sealed class RoleDeletedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие удаления роли.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public RoleDeletedEvent(Guid roleId, Guid tenantId)
    {
        RoleId = roleId;
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid RoleId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
