namespace Identity.UnitTests.Common.TestDataBuilders;

using Identity.Domain.Entities;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Builder для создания тестовых данных Role.
/// </summary>
internal sealed class RoleBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _tenantId = Guid.NewGuid();
    private string _name = "Test Role";
    private string? _description;
    private bool _isSystem = false;
    private IDateTimeProvider? _dateTimeProvider;

    /// <summary>
    /// Устанавливает идентификатор роли.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    /// <summary>
    /// Устанавливает идентификатор арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    /// <summary>
    /// Устанавливает название роли.
    /// </summary>
    /// <param name="name">Название.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    /// <summary>
    /// Устанавливает описание роли.
    /// </summary>
    /// <param name="description">Описание.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    /// <summary>
    /// Устанавливает флаг системной роли.
    /// </summary>
    /// <param name="isSystem">Флаг системной роли.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithIsSystem(bool isSystem)
    {
        _isSystem = isSystem;
        return this;
    }

    /// <summary>
    /// Устанавливает провайдер времени.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public RoleBuilder WithDateTimeProvider(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        return this;
    }

    /// <summary>
    /// Создает экземпляр Role.
    /// </summary>
    /// <returns>Созданный Role.</returns>
    public Role Build()
    {
        return new Role(_id, _tenantId, _name, _description, _isSystem, _dateTimeProvider);
    }
}
