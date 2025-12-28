namespace Identity.Domain.DomainEvents;

using Ardalis.SharedKernel;

/// <summary>
/// Событие изменения имени пользователя.
/// </summary>
public sealed class UserNameChangedEvent : DomainEventBase
{
    /// <summary>
    /// Создает новое событие изменения имени пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="firstName">Имя пользователя.</param>
    /// <param name="lastName">Фамилия пользователя.</param>
    public UserNameChangedEvent(Guid userId, Guid tenantId, string firstName, string lastName)
    {
        UserId = userId;
        TenantId = tenantId;
        FirstName = firstName;
        LastName = lastName;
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
    /// Имя пользователя.
    /// </summary>
    public string FirstName { get; }

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public string LastName { get; }
}
