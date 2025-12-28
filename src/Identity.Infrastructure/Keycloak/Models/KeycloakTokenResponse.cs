namespace Identity.Infrastructure.Keycloak.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Ответ с токеном от Keycloak.
/// </summary>
public sealed class KeycloakTokenResponse
{
    /// <summary>
    /// Access token.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    /// <summary>
    /// Время жизни токена в секундах.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Refresh token.
    /// </summary>
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Время жизни refresh token в секундах.
    /// </summary>
    [JsonPropertyName("refresh_expires_in")]
    public int RefreshExpiresIn { get; set; }

    /// <summary>
    /// Тип токена.
    /// </summary>
    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    /// <summary>
    /// Область действия токена.
    /// </summary>
    [JsonPropertyName("scope")]
    public string? Scope { get; set; }
}
