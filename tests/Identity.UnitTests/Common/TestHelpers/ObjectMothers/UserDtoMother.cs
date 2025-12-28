namespace Identity.UnitTests.Common.TestHelpers.ObjectMothers;

using Identity.Application.DTOs;

/// <summary>
/// Object Mother для создания тестовых UserDto объектов.
/// </summary>
internal static class UserDtoMother
{
    /// <summary>
    /// Создает UserDto с значениями по умолчанию.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес.</param>
    /// <param name="firstName">Имя.</param>
    /// <param name="lastName">Фамилия.</param>
    /// <returns>UserDto с указанными значениями.</returns>
    public static UserDto Create(
        Guid id,
        Guid tenantId,
        string email,
        string firstName,
        string lastName)
    {
        return new UserDto(
            id,
            tenantId,
            email,
            firstName,
            lastName,
            null,
            true,
            [],
            DateTime.UtcNow,
            null,
            null,
            null);
    }

    /// <summary>
    /// Создает UserDto с полными значениями.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес.</param>
    /// <param name="firstName">Имя.</param>
    /// <param name="lastName">Фамилия.</param>
    /// <param name="keycloakUserId">Идентификатор Keycloak.</param>
    /// <param name="isActive">Флаг активности.</param>
    /// <param name="roleIds">Идентификаторы ролей.</param>
    /// <returns>UserDto с указанными значениями.</returns>
    public static UserDto CreateFull(
        Guid id,
        Guid tenantId,
        string email,
        string firstName,
        string lastName,
        string? keycloakUserId,
        bool isActive,
        IReadOnlyCollection<Guid> roleIds)
    {
        return new UserDto(
            id,
            tenantId,
            email,
            firstName,
            lastName,
            keycloakUserId,
            isActive,
            roleIds,
            DateTime.UtcNow,
            null,
            null,
            null);
    }
}
