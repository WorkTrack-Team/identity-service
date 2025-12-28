using Moq;

namespace Identity.IntegrationTests.Endpoints;

using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Identity.Api.Endpoints.Tenants.Requests;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

/// <summary>
/// Интеграционные тесты для эндпоинтов Tenant.
/// </summary>
public sealed class TenantEndpointIntegrationTests : IClassFixture<IntegrationTestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly IntegrationTestWebApplicationFactory _factory;

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantEndpointIntegrationTests"/> class.
    /// </summary>
    /// <param name="factory">The factory for creating the test web application.</param>
    public TenantEndpointIntegrationTests(IntegrationTestWebApplicationFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Tests that creating a tenant returns the created tenant and saves it to the database.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Fact]
    public async Task CreateTenant_ShouldReturnCreatedTenant_AndSaveToDatabase()
    {
        // Arrange
        var request = new CreateTenantRequest
        {
            Name = "Test Tenant",
            Slug = $"test-tenant-{Guid.NewGuid():N}",
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/v1/tenants", request);

        // Assert - проверка HTTP ответа
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        CreateTenantResponse? content = await response.Content.ReadFromJsonAsync<CreateTenantResponse>();
        content.Should().NotBeNull();
        content.Name.Should().Be(request.Name);
        content.Slug.Should().Be(request.Slug);
        content.Id.Should().NotBeEmpty();

        // Assert - проверка записи в БД
        await using AsyncServiceScope scope = _factory.Services.CreateAsyncScope();
        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Tenant? savedTenant = await dbContext.Tenants.FindAsync([content.Id]);
        savedTenant.Should().NotBeNull();
        savedTenant.Name.Should().Be(request.Name);
        savedTenant.Slug.Should().Be(request.Slug);

        // Assert - проверка публикации события в Kafka
        _factory.MockCapPublisher.Verify(
            x => x.PublishAsync(
                It.IsAny<string>(),
                It.IsAny<object>(),
                It.IsAny<IDictionary<string, string?>>(),
                It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);
    }

    /// <summary>
    /// Проверяет получение списка tenants.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную операцию.</returns>
    [Fact]
    public async Task ListTenants_ShouldReturnPagedResults()
    {
        // Arrange
        // Создаем tenant для теста
        var createRequest = new CreateTenantRequest
        {
            Name = "Test Tenant for List",
            Slug = $"test-tenant-list-{Guid.NewGuid():N}",
        };

        await _client.PostAsJsonAsync("/api/v1/tenants", createRequest);

        // Act
        HttpResponseMessage response = await _client.GetAsync(new Uri("/api/v1/tenants?pageNumber=1&pageSize=10", UriKind.Relative));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        ListTenantsResponse? content = await response.Content.ReadFromJsonAsync<ListTenantsResponse>();
        content.Should().NotBeNull();
        content.Items.Should().NotBeEmpty();
        content.TotalCount.Should().BeGreaterThan(0);
    }

    /// <summary>
    /// Вспомогательный класс для ответа создания tenant.
    /// </summary>
    private sealed record CreateTenantResponse
    {
        public Guid Id { get; }
        public string Name { get; init; } = string.Empty;
        public string Slug { get; init; } = string.Empty;
    }

    /// <summary>
    /// Вспомогательный класс для ответа списка tenants.
    /// </summary>
    private sealed record ListTenantsResponse
    {
        public List<CreateTenantResponse> Items { get; init; } = [];

        public int TotalCount { get; }
    }
}
