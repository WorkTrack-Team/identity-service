namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие создания разрешения.
/// </summary>
public sealed class PermissionCreatedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие создания разрешения.
    /// </summary>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="resource">Ресурс разрешения.</param>
    /// <param name="action">Действие разрешения.</param>
    /// <param name="field">Поле для field-level ACL (необязательно).</param>
    public PermissionCreatedEvent(Guid permissionId, Guid tenantId, string resource, string action, string? field)
    {
        PermissionId = permissionId;
        TenantId = tenantId;
        Resource = resource;
        Action = action;
        Field = field;
    }

    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid PermissionId { get; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Ресурс разрешения.
    /// </summary>
    public string Resource { get; }

    /// <summary>
    /// Действие разрешения.
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// Поле для field-level ACL (необязательно).
    /// </summary>
    public string? Field { get; }
}
