namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;
using MediatR;

/// <summary>
/// Событие удаления разрешения у роли.
/// </summary>
public sealed class RolePermissionRemovedEvent : DomainEventBase, INotification
{
    /// <summary>
    /// Создает новое событие удаления разрешения у роли.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    public RolePermissionRemovedEvent(Guid roleId, Guid tenantId, Guid permissionId)
    {
        RoleId = roleId;
        TenantId = tenantId;
        PermissionId = permissionId;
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
    /// Идентификатор разрешения.
    /// </summary>
    public Guid PermissionId { get; }
}
