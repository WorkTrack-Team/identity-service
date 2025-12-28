namespace Identity.Infrastructure.Keycloak.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Запрос на создание пользователя в Keycloak.
/// </summary>
public sealed class CreateKeycloakUserRequest
{
    /// <summary>
    /// Имя пользователя.
    /// </summary>
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Email адрес.
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Имя.
    /// </summary>
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    /// <summary>
    /// Фамилия.
    /// </summary>
    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    /// <summary>
    /// Флаг активности.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Временный пароль (если требуется).
    /// </summary>
    [JsonPropertyName("credentials")]
    public List<KeycloakCredential>? Credentials { get; set; }

    /// <summary>
    /// Атрибуты пользователя.
    /// </summary>
    [JsonPropertyName("attributes")]
    public Dictionary<string, string[]>? Attributes { get; set; }
}
