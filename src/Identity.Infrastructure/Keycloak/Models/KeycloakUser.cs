namespace Identity.Infrastructure.Keycloak.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Модель пользователя Keycloak.
/// </summary>
public sealed class KeycloakUser
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Имя пользователя.
    /// </summary>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    /// <summary>
    /// Email адрес.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Флаг верификации email.
    /// </summary>
    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; set; }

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
    public bool Enabled { get; set; }

    /// <summary>
    /// Атрибуты пользователя.
    /// </summary>
    [JsonPropertyName("attributes")]
    public Dictionary<string, string[]>? Attributes { get; set; }
}
