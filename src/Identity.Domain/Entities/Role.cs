namespace Identity.Domain.Entities;

using Ardalis.SharedKernel;
using DomainEvents;
using WorkTrack.Data.Domain;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Роль для RBAC.
/// </summary>
public sealed class Role : IHasDomainEvents, IAuditableEntity, ISoftDeletable, ITenantEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];
    private readonly HashSet<Guid> _permissionIds = [];

    /// <summary>
    /// Создает новую роль.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название роли.</param>
    /// <param name="description">Описание роли.</param>
    /// <param name="isSystem">Флаг системной роли.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public Role(
        Guid id,
        Guid tenantId,
        string name,
        string? description = null,
        bool isSystem = false,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrEmpty(id);
        Guard.Against.NullOrEmpty(tenantId);
        Guard.Against.NullOrWhiteSpace(name);

        Id = id;
        TenantId = tenantId;
        Name = name;
        Description = description;
        IsSystem = isSystem;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new RoleCreatedEvent(Id, TenantId, Name, IsSystem));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private Role()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Уникальный идентификатор роли.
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
    /// Название роли.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Описание роли.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Флаг системной роли (нельзя изменять).
    /// </summary>
    public bool IsSystem { get; private set; }

    /// <summary>
    /// Идентификаторы разрешений роли.
    /// </summary>
    public IReadOnlySet<Guid> PermissionIds => _permissionIds;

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
    /// Обновляет название роли.
    /// </summary>
    /// <param name="name">Новое название.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateName(string name, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrWhiteSpace(name);
        if (IsSystem)
        {
            throw new InvalidOperationException("Cannot modify system role");
        }

        if (Name == name)
        {
            return;
        }

        Name = name;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new RoleNameChangedEvent(Id, TenantId, Name));
    }

    /// <summary>
    /// Обновляет описание роли.
    /// </summary>
    /// <param name="description">Новое описание.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateDescription(string? description, IDateTimeProvider? dateTimeProvider = null)
    {
        if (Description == description)
        {
            return;
        }

        Description = description;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new RoleDescriptionChangedEvent(Id, TenantId, Description));
    }

    /// <summary>
    /// Добавляет разрешение роли.
    /// </summary>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void AddPermission(Guid permissionId, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(permissionId);
        if (!_permissionIds.Add(permissionId))
        {
            return;
        }

        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new RolePermissionAddedEvent(Id, TenantId, permissionId));
    }

    /// <summary>
    /// Удаляет разрешение у роли.
    /// </summary>
    /// <param name="permissionId">Идентификатор разрешения.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void RemovePermission(Guid permissionId, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.Default(permissionId);
        if (!_permissionIds.Remove(permissionId))
        {
            return;
        }

        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new RolePermissionRemovedEvent(Id, TenantId, permissionId));
    }

    /// <summary>
    /// Выполняет мягкое удаление роли.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Delete(IDateTimeProvider? dateTimeProvider = null)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("Cannot delete system role");
        }

        IsDeleted = true;
        DateTime now = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = now;
        DeletedAt = now;
        AddDomainEvent(new RoleDeletedEvent(Id, TenantId));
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
    /// Получает идентификаторы разрешений для внутреннего использования (EF Core, Infrastructure).
    /// </summary>
    /// <returns>Внутренняя коллекция идентификаторов разрешений.</returns>
    internal HashSet<Guid> GetPermissionIds() => _permissionIds;
}
