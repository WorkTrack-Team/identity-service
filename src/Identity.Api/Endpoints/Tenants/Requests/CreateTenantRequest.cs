namespace Identity.Api.Endpoints.Tenants.Requests;

/// <summary>
/// Запрос на создание арендатора.
/// </summary>
internal sealed record CreateTenantRequest
{
    /// <summary>
    /// Название арендатора.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Slug арендатора (уникальный идентификатор).
    /// </summary>
    public string Slug { get; init; } = string.Empty;
}
