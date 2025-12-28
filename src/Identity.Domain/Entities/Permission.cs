namespace Identity.Domain.Entities;

using Ardalis.SharedKernel;
using DomainEvents;
using WorkTrack.Data.Domain;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Разрешение для RBAC и field-level ACL.
/// </summary>
public sealed class Permission : IHasDomainEvents, IAuditableEntity, ISoftDeletable, ITenantEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Создает новое разрешение.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="resource">Ресурс разрешения.</param>
    /// <param name="action">Действие разрешения.</param>
    /// <param name="field">Поле для field-level ACL (необязательно).</param>
    /// <param name="description">Описание разрешения.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public Permission(
        Guid id,
        Guid tenantId,
        string resource,
        string action,
        string? field = null,
        string? description = null,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrEmpty(id);
        Guard.Against.NullOrEmpty(tenantId);
        Guard.Against.NullOrWhiteSpace(resource);
        Guard.Against.NullOrWhiteSpace(action);

        Id = id;
        TenantId = tenantId;
        Resource = resource;
        Action = action;
        Field = field;
        Description = description;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new PermissionCreatedEvent(Id, TenantId, Resource, Action, Field));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private Permission()
    {
        Resource = string.Empty;
        Action = string.Empty;
    }

    /// <summary>
    /// Уникальный идентификатор разрешения.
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
    /// Ресурс разрешения.
    /// </summary>
    public string Resource { get; private set; }

    /// <summary>
    /// Действие разрешения.
    /// </summary>
    public string Action { get; private set; }

    /// <summary>
    /// Поле для field-level ACL (необязательно).
    /// </summary>
    public string? Field { get; private set; }

    /// <summary>
    /// Описание разрешения.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Полное имя разрешения (Resource.Field.Action или Resource.Action).
    /// </summary>
    public string FullName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Field))
            {
                // Оптимизация через string.Create для уменьшения аллокаций
                return string.Create(
                    Resource.Length + Action.Length + 1,
                    (Resource, Action),
                    (span, state) =>
                    {
                        state.Resource.AsSpan().CopyTo(span);
                        span[state.Resource.Length] = '.';
                        state.Action.AsSpan().CopyTo(span[(state.Resource.Length + 1) ..]);
                    });
            }

            return string.Create(
                Resource.Length + Field.Length + Action.Length + 2,
                (Resource, Field, Action),
                (span, state) =>
                {
                    int offset = 0;
                    state.Resource.AsSpan().CopyTo(span);
                    offset += state.Resource.Length;
                    span[offset++] = '.';
                    state.Field.AsSpan().CopyTo(span[offset..]);
                    offset += state.Field.Length;
                    span[offset++] = '.';
                    state.Action.AsSpan().CopyTo(span[offset..]);
                });
        }
    }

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
    /// Обновляет описание разрешения.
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
        AddDomainEvent(new PermissionDescriptionChangedEvent(Id, TenantId, Description));
    }

    /// <summary>
    /// Выполняет мягкое удаление разрешения.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Delete(IDateTimeProvider? dateTimeProvider = null)
    {
        IsDeleted = true;
        DateTime now = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = now;
        DeletedAt = now;
        AddDomainEvent(new PermissionDeletedEvent(Id, TenantId));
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
}
