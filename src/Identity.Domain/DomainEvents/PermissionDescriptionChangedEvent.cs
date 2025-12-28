namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие изменения описания разрешения.
/// </summary>
public sealed class PermissionDescriptionChangedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие изменения описания разрешения.
    /// </summary>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="description">Новое описание разрешения.</param>
    public PermissionDescriptionChangedEvent(Guid permissionId, Guid tenantId, string? description)
    {
        PermissionId = permissionId;
        TenantId = tenantId;
        Description = description;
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
    /// Новое описание разрешения.
    /// </summary>
    public string? Description { get; }
}
