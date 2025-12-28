namespace Identity.Api.Endpoints.Tenants.Requests;

/// <summary>
/// Запрос на обновление арендатора.
/// </summary>
internal sealed record UpdateTenantRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Новое название арендатора (опционально).
    /// </summary>
    public string? Name { get; init; }
}
