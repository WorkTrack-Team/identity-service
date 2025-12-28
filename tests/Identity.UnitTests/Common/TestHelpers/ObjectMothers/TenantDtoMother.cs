namespace Identity.UnitTests.Common.TestHelpers.ObjectMothers;

using Identity.Application.DTOs;

/// <summary>
/// Object Mother для создания тестовых TenantDto объектов.
/// </summary>
internal static class TenantDtoMother
{
    /// <summary>
    /// Создает TenantDto с значениями по умолчанию.
    /// </summary>
    /// <param name="id">Идентификатор арендатора.</param>
    /// <param name="name">Название арендатора.</param>
    /// <param name="slug">Slug арендатора.</param>
    /// <returns>TenantDto с указанными значениями.</returns>
    public static TenantDto Create(
        Guid id,
        string name,
        string slug)
    {
        return new TenantDto(
            id,
            name,
            slug,
            true,
            DateTime.UtcNow,
            null,
            null,
            null);
    }
}
