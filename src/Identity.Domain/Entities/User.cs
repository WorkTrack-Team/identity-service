namespace Identity.Domain.Entities;

using Ardalis.SharedKernel;
using DomainEvents;
using WorkTrack.Data.Domain;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Агрегат пользователя.
/// </summary>
public sealed class User : IHasDomainEvents, IAuditableEntity, ISoftDeletable, ITenantEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];
    private readonly HashSet<Guid> _roleIds = [];

    /// <summary>
    /// Создает нового пользователя.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес пользователя.</param>
    /// <param name="firstName">Имя пользователя.</param>
    /// <param name="lastName">Фамилия пользователя.</param>
    /// <param name="keycloakUserId">Идентификатор пользователя в Keycloak.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public User(
        Guid id,
        Guid tenantId,
        string email,
        string firstName,
        string lastName,
        string? keycloakUserId = null,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrEmpty(id);
        Guard.Against.NullOrEmpty(tenantId);
        Guard.Against.NullOrWhiteSpace(email);
        Guard.Against.NullOrWhiteSpace(firstName);
        Guard.Against.NullOrWhiteSpace(lastName);

        Id = id;
        TenantId = tenantId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        KeycloakUserId = keycloakUserId;
        IsActive = true;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new UserCreatedEvent(Id, TenantId, Email));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private User()
    {
        Email = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
    }

    /// <summary>
    /// Уникальный идентификатор пользователя.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Явная реализация ITenantEntity.TenantId для поддержки многоарендности.
    /// </summary>
    Guid ITenantEntity.TenantId
    {
        get => TenantId;
        set => TenantId = value;
    }

    /// <summary>
    /// Email адрес пользователя.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Имя пользователя.
    /// </summary>
    public string FirstName { get; private set; }

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public string LastName { get; private set; }

    /// <summary>
    /// Идентификатор пользователя в Keycloak.
    /// </summary>
    public string? KeycloakUserId { get; private set; }

    /// <summary>
    /// Флаг активности пользователя.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Идентификаторы ролей пользователя.
    /// </summary>
    public IReadOnlySet<Guid> RoleIds => _roleIds;

    /// <summary>
    /// ID пользователя, который создал запись.
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// ID пользователя, который последним обновил запись.
    /// </summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// Дата и время последнего обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Флаг мягкого удаления.
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Дата и время удаления.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Список доменных событий.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Обновляет имя и фамилию пользователя.
    /// </summary>
    /// <param name="firstName">Новое имя.</param>
    /// <param name="lastName">Новая фамилия.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateName(string firstName, string lastName, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrWhiteSpace(firstName);
        Guard.Against.NullOrWhiteSpace(lastName);

        FirstName = firstName;
        LastName = lastName;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserNameChangedEvent(Id, TenantId, FirstName, LastName));
    }

    /// <summary>
    /// Обновляет email адрес пользователя.
    /// </summary>
    /// <param name="email">Новый email.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateEmail(string email, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrWhiteSpace(email);
        if (Email == email)
        {
            return;
        }

        Email = email;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserEmailChangedEvent(Id, TenantId, Email));
    }

    /// <summary>
    /// Назначает роль пользователю.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void AssignRole(Guid roleId, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(roleId);
        if (!_roleIds.Add(roleId))
        {
            return;
        }

        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserRoleAssignedEvent(Id, TenantId, roleId));
    }

    /// <summary>
    /// Удаляет роль у пользователя.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void RemoveRole(Guid roleId, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(roleId);
        if (!_roleIds.Remove(roleId))
        {
            return;
        }

        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserRoleRemovedEvent(Id, TenantId, roleId));
    }

    /// <summary>
    /// Активирует пользователя.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Activate(IDateTimeProvider? dateTimeProvider = null)
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserActivatedEvent(Id, TenantId));
    }

    /// <summary>
    /// Деактивирует пользователя.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Deactivate(IDateTimeProvider? dateTimeProvider = null)
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new UserDeactivatedEvent(Id, TenantId));
    }

    /// <summary>
    /// Выполняет мягкое удаление пользователя.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Delete(IDateTimeProvider? dateTimeProvider = null)
    {
        IsDeleted = true;
        DateTime now = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = now;
        DeletedAt = now;
        AddDomainEvent(new UserDeletedEvent(Id, TenantId));
    }

    /// <summary>
    /// Добавляет доменное событие.
    /// </summary>
    /// <param name="domainEvent">Доменное событие для добавления.</param>
    public void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvents.Add(domainEvent);

    /// <summary>
    /// Очищает доменные события.
    /// </summary>
    public void ClearDomainEvents() =>
        _domainEvents.Clear();

    /// <summary>
    /// Получает идентификаторы ролей для внутреннего использования (EF Core, Infrastructure).
    /// </summary>
    /// <returns>Внутренняя коллекция идентификаторов ролей.</returns>
    internal HashSet<Guid> GetRoleIds() => _roleIds;

    /// <summary>
    /// Устанавливает идентификатор пользователя в Keycloak.
    /// </summary>
    /// <param name="keycloakUserId">Идентификатор пользователя в Keycloak.</param>
    public void SetKeycloakUserId(string keycloakUserId)
    {
        Guard.Against.NullOrWhiteSpace(keycloakUserId);
        KeycloakUserId = keycloakUserId;
    }
}
