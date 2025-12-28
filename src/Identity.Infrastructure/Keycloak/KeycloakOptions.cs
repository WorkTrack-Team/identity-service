namespace Identity.Infrastructure.Keycloak;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Настройки Keycloak.
/// </summary>
public sealed class KeycloakOptions
{
    /// <summary>
    /// Базовый URL Keycloak сервера.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI properties should not be strings", Justification = "Required for configuration binding")]
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Название realm.
    /// </summary>
    public string Realm { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор административного клиента.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Секрет административного клиента.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;
}
