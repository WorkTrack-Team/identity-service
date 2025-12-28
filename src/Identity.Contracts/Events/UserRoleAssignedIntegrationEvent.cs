namespace Identity.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие назначения роли пользователю.
/// </summary>
[IntegrationEvent("identity.user.role.assigned.v1", "Роль назначена пользователю")]
public sealed record UserRoleAssignedIntegrationEvent(
    Guid UserId,
    Guid RoleId,
    Guid TenantId,
    DateTime AssignedAt)
    : BaseIntegrationEvent;
