namespace Identity.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие создания роли.
/// </summary>
[IntegrationEvent("identity.role.created.v1", "Роль создана")]
public sealed record RoleCreatedIntegrationEvent(
    Guid RoleId,
    Guid TenantId,
    string Name,
    string? Description,
    bool IsSystem,
    DateTime CreatedAt)
    : BaseIntegrationEvent;
