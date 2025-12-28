namespace Identity.UnitTests.Common.TestHelpers.ObjectMothers;

using Identity.Application.DTOs;

/// <summary>
/// Object Mother для создания тестовых PermissionDto объектов.
/// </summary>
internal static class PermissionDtoMother
{
    /// <summary>
    /// Создает PermissionDto с значениями по умолчанию.
    /// </summary>
    /// <param name="id">Идентификатор разрешения.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="resource">Ресурс разрешения.</param>
    /// <param name="action">Действие разрешения.</param>
    /// <param name="field">Поле для field-level ACL.</param>
    /// <param name="description">Описание разрешения.</param>
    /// <returns>PermissionDto с указанными значениями.</returns>
    public static PermissionDto Create(
        Guid id,
        Guid tenantId,
        string resource,
        string action,
        string? field,
        string? description)
    {
        string fullName = string.IsNullOrWhiteSpace(field)
            ? $"{resource}.{action}"
            : $"{resource}.{field}.{action}";

        return new PermissionDto(
            id,
            tenantId,
            resource,
            action,
            field,
            description,
            fullName,
            DateTime.UtcNow,
            null,
            null,
            null);
    }
}
