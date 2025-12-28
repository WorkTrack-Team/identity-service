namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;
using MediatR;

/// <summary>
/// Событие удаления роли у пользователя.
/// </summary>
public sealed class UserRoleRemovedEvent : DomainEventBase, INotification
{
    /// <summary>
    /// Создает новое событие удаления роли у пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="roleId">Идентификатор роли.</param>
    public UserRoleRemovedEvent(Guid userId, Guid tenantId, Guid roleId)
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
