namespace Identity.Api.Endpoints.Tenants.Requests;

/// <summary>
/// Запрос на удаление арендатора.
/// </summary>
internal sealed record DeleteTenantRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid Id { get; init; }
}
