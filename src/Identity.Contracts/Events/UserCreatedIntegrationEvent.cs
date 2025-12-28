namespace Identity.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие создания пользователя.
/// </summary>
[IntegrationEvent("identity.user.created.v1", "Пользователь создан")]
public sealed record UserCreatedIntegrationEvent(
    Guid UserId,
    Guid TenantId,
    string Email,
    string FirstName,
    string LastName,
    string? KeycloakUserId,
    DateTime CreatedAt)
    : BaseIntegrationEvent;
