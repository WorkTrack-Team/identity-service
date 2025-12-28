namespace Identity.UnitTests.Common.TestHelpers.ObjectMothers;

using Identity.Application.DTOs;

/// <summary>
/// Object Mother для создания тестовых RoleDto объектов.
/// </summary>
internal static class RoleDtoMother
{
    /// <summary>
    /// Создает RoleDto с значениями по умолчанию.
    /// </summary>
    /// <param name="id">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название роли.</param>
    /// <param name="description">Описание роли.</param>
    /// <param name="isSystem">Флаг системной роли.</param>
    /// <returns>RoleDto с указанными значениями.</returns>
    public static RoleDto Create(
        Guid id,
        Guid tenantId,
        string name,
        string? description,
        bool isSystem)
    {
        return new RoleDto(
            id,
            tenantId,
            name,
            description,
            isSystem,
            [],
            DateTime.UtcNow,
            null,
            null,
            null);
    }

    /// <summary>
    /// Создает RoleDto с полными значениями.
    /// </summary>
    /// <param name="id">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="name">Название роли.</param>
    /// <param name="description">Описание роли.</param>
    /// <param name="isSystem">Флаг системной роли.</param>
    /// <param name="permissionIds">Идентификаторы разрешений.</param>
    /// <returns>RoleDto с указанными значениями.</returns>
    public static RoleDto CreateFull(
        Guid id,
        Guid tenantId,
        string name,
        string? description,
        bool isSystem,
        IReadOnlyCollection<Guid> permissionIds)
    {
        return new RoleDto(
            id,
            tenantId,
            name,
            description,
            isSystem,
            permissionIds,
            DateTime.UtcNow,
            DateTime.UtcNow,
            null,
            null);
    }
}
