namespace Identity.Api.Endpoints.Tenants.Requests;

/// <summary>
/// Запрос на получение арендатора.
/// </summary>
internal sealed record GetTenantRequest
{
    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid Id { get; init; }
}
