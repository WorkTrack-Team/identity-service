namespace Identity.UnitTests.Common.TestDataBuilders;

using Identity.Domain.Entities;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Builder для создания тестовых данных Tenant.
/// </summary>
internal sealed class TenantBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Test Tenant";
    private string _slug = "test-tenant";
    private IDateTimeProvider? _dateTimeProvider;

    /// <summary>
    /// Устанавливает идентификатор арендатора.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public TenantBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    /// <summary>
    /// Устанавливает название арендатора.
    /// </summary>
    /// <param name="name">Название.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public TenantBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    /// <summary>
    /// Устанавливает slug арендатора.
    /// </summary>
    /// <param name="slug">Slug.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public TenantBuilder WithSlug(string slug)
    {
        _slug = slug;
        return this;
    }

    /// <summary>
    /// Устанавливает провайдер времени.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public TenantBuilder WithDateTimeProvider(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        return this;
    }

    /// <summary>
    /// Создает экземпляр Tenant.
    /// </summary>
    /// <returns>Созданный Tenant.</returns>
    public Tenant Build()
    {
        return new Tenant(_id, _name, _slug, _dateTimeProvider);
    }
}
