namespace Identity.Infrastructure.Keycloak.Models;

using System.Text.Json.Serialization;

/// <summary>
/// Учетные данные Keycloak.
/// </summary>
public sealed class KeycloakCredential
{
    /// <summary>
    /// Тип учетных данных.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "password";

    /// <summary>
    /// Значение (пароль).
    /// </summary>
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Флаг временного пароля.
    /// </summary>
    [JsonPropertyName("temporary")]
    public bool Temporary { get; set; } = true;
}
