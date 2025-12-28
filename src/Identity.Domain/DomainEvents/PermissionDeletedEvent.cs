namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие удаления разрешения.
/// </summary>
public sealed class PermissionDeletedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие удаления разрешения.
    /// </summary>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    public PermissionDeletedEvent(Guid permissionId, Guid tenantId)
    {
        PermissionId = permissionId;
        TenantId = tenantId;
    }

    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid PermissionId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }
}
