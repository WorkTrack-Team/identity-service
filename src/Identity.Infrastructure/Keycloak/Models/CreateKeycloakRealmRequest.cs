namespace Identity.Infrastructure.Keycloak.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Запрос на создание realm в Keycloak.
/// </summary>
public sealed class CreateKeycloakRealmRequest
{
    /// <summary>
    /// Имя realm (должно быть уникальным).
    /// </summary>
    [JsonPropertyName("realm")]
    public string Realm { get; set; } = string.Empty;

    /// <summary>
    /// Флаг активности realm.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;
}
