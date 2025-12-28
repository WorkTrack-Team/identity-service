namespace Identity.Contracts.Events;

using WorkTrack.Events;
using WorkTrack.Events.Attributes;

/// <summary>
/// Интеграционное событие создания арендатора.
/// </summary>
[IntegrationEvent("identity.tenant.created.v1", "Арендатор создан")]
public sealed record TenantCreatedIntegrationEvent(
    Guid TenantId,
    string Name,
    string Slug,
    DateTime CreatedAt)
    : BaseIntegrationEvent;
