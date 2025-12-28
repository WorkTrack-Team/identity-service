namespace Identity.Domain.Entities;

using Ardalis.SharedKernel;
using DomainEvents;
using WorkTrack.Data.Domain;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Агрегат арендатора (tenant) для мультиарендности.
/// </summary>
public sealed class Tenant : IHasDomainEvents, IAuditableEntity, ISoftDeletable
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Создает нового арендатора.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="name">Название арендатора.</param>
    /// <param name="slug">Уникальный slug арендатора.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public Tenant(
        Guid id,
        string name,
        string slug,
        IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrEmpty(id);
        Guard.Against.NullOrWhiteSpace(name);
        Guard.Against.NullOrWhiteSpace(slug);

        Id = id;
        Name = name;
        Slug = slug;
        IsActive = true;
        CreatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        AddDomainEvent(new TenantCreatedEvent(Id, Name, Slug));
    }

    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private Tenant()
    {
        Name = string.Empty;
        Slug = string.Empty;
    }

    /// <summary>
    /// Уникальный идентификатор арендатора.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Название арендатора.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Уникальный slug арендатора.
    /// </summary>
    public string Slug { get; private set; }

    /// <summary>
    /// Флаг активности арендатора.
    /// </summary>
    public bool IsActive { get; private set; }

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
    /// Обновляет название арендатора.
    /// </summary>
    /// <param name="name">Новое название.</param>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void UpdateName(string name, IDateTimeProvider? dateTimeProvider = null)
    {
        Guard.Against.NullOrWhiteSpace(name);
        if (Name == name)
        {
            return;
        }

        Name = name;
        UpdatedAt = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        AddDomainEvent(new TenantNameChangedEvent(Id, Name));
    }

    /// <summary>
    /// Активирует арендатора.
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
        AddDomainEvent(new TenantActivatedEvent(Id));
    }

    /// <summary>
    /// Деактивирует арендатора.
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
        AddDomainEvent(new TenantDeactivatedEvent(Id));
    }

    /// <summary>
    /// Выполняет мягкое удаление арендатора.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    public void Delete(IDateTimeProvider? dateTimeProvider = null)
    {
        IsDeleted = true;
        DateTime now = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        UpdatedAt = now;
        DeletedAt = now;
        AddDomainEvent(new TenantDeletedEvent(Id));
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
