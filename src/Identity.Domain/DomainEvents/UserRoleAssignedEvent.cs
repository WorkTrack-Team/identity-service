namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;
using MediatR;

/// <summary>
/// Событие назначения роли пользователю.
/// </summary>
public sealed class UserRoleAssignedEvent : DomainEventBase, INotification
{
    /// <summary>
    /// Создает новое событие назначения роли пользователю.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="roleId">Идентификатор роли.</param>
    public UserRoleAssignedEvent(Guid userId, Guid tenantId, Guid roleId)
    {
        UserId = userId;
        TenantId = tenantId;
        RoleId = roleId;
    }

    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public Guid RoleId { get; }
}
