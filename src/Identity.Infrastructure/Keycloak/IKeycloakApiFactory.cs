using System.Net.Http.Headers;

using Ardalis.GuardClauses;

using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Keycloak;

using Refit;

/// <summary>
/// Фабрика для создания аутентифицированных Keycloak API клиентов.
/// </summary>
/// <param name="httpClientFactory">Фабрика HTTP клиентов.</param>
/// <param name="options">Настройки Keycloak.</param>
public sealed class KeycloakApiFactory(
    IHttpClientFactory httpClientFactory,
    IOptions<KeycloakOptions> options)
{
    /// <summary>
    /// Создает аутентифицированный Keycloak API клиент с указанным токеном.
    /// </summary>
    /// <param name="accessToken">Токен доступа.</param>
    /// <returns>Аутентифицированный API клиент.</returns>
    public IKeycloakApi CreateAuthenticatedApi(string accessToken)
    {
        Guard.Against.NullOrWhiteSpace(accessToken);

        HttpClient httpClient = httpClientFactory.CreateClient(nameof(KeycloakService));
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        if (httpClient.BaseAddress == null && !string.IsNullOrWhiteSpace(options.Value.BaseUrl))
        {
            httpClient.BaseAddress = new Uri(options.Value.BaseUrl);
        }

        return RestService.For<IKeycloakApi>(httpClient);
    }
}
