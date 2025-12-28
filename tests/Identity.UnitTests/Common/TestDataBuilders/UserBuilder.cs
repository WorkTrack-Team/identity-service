namespace Identity.UnitTests.Common.TestDataBuilders;

using Identity.Domain.Entities;
using WorkTrack.ServiceFoundation.Time;

/// <summary>
/// Builder для создания тестовых данных User.
/// </summary>
internal sealed class UserBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _tenantId = Guid.NewGuid();
    private string _email = "test@example.com";
    private string _firstName = "John";
    private string _lastName = "Doe";
    private string? _keycloakUserId;
    private IDateTimeProvider? _dateTimeProvider;

    /// <summary>
    /// Устанавливает идентификатор пользователя.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    /// <summary>
    /// Устанавливает идентификатор арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithTenantId(Guid tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    /// <summary>
    /// Устанавливает email пользователя.
    /// </summary>
    /// <param name="email">Email адрес.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    /// <summary>
    /// Устанавливает имя пользователя.
    /// </summary>
    /// <param name="firstName">Имя.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    /// <summary>
    /// Устанавливает фамилию пользователя.
    /// </summary>
    /// <param name="lastName">Фамилия.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    /// <summary>
    /// Устанавливает идентификатор пользователя в Keycloak.
    /// </summary>
    /// <param name="keycloakUserId">Идентификатор в Keycloak.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithKeycloakUserId(string keycloakUserId)
    {
        _keycloakUserId = keycloakUserId;
        return this;
    }

    /// <summary>
    /// Устанавливает провайдер времени.
    /// </summary>
    /// <param name="dateTimeProvider">Провайдер времени.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    public UserBuilder WithDateTimeProvider(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
        return this;
    }

    /// <summary>
    /// Создает экземпляр User.
    /// </summary>
    /// <returns>Созданный User.</returns>
    public User Build()
    {
        return new User(_id, _tenantId, _email, _firstName, _lastName, _keycloakUserId, _dateTimeProvider);
    }
}
