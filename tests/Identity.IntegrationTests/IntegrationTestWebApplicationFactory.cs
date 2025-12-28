using Ardalis.GuardClauses;

namespace Identity.IntegrationTests;

using DotNetCore.CAP;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

/// <summary>
/// Фабрика для создания веб-приложения для интеграционных тестов с Testcontainers.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1515:Make class internal", Justification = "Public required for IClassFixture in tests")]
public sealed class IntegrationTestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer;
    private readonly RedisContainer _redisContainer;
    private readonly Mock<ICapPublisher> _mockCapPublisher;

    /// <summary>
    /// Initializes a new instance of the <see cref="IntegrationTestWebApplicationFactory"/> class.
    /// </summary>
    public IntegrationTestWebApplicationFactory()
    {
        _postgresContainer = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase("identity_test_db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        _redisContainer = new RedisBuilder()
            .WithImage("redis:7-alpine")
            .Build();

        _mockCapPublisher = new Mock<ICapPublisher>();
    }

    /// <summary>
    /// Получает строку подключения к PostgreSQL.
    /// </summary>
    public string PostgresConnectionString => _postgresContainer.GetConnectionString();

    /// <summary>
    /// Получает строку подключения к Redis.
    /// </summary>
    public string RedisConnectionString => _redisContainer.GetConnectionString();

    /// <summary>
    /// Получает мок публикатора CAP для проверки публикации событий.
    /// </summary>
    public Mock<ICapPublisher> MockCapPublisher => _mockCapPublisher;

    /// <summary>
    /// Configures the web host builder for testing.
    /// </summary>
    /// <param name="builder">The web host builder.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Guard.Against.Null(builder);
        builder.UseEnvironment("Test");

        builder.ConfigureAppConfiguration(config =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = PostgresConnectionString,
                ["ConnectionStrings:Redis"] = RedisConnectionString,
            });
        });

        builder.ConfigureServices(services =>
        {
            // Заменяем ICapPublisher на мок для тестирования публикации событий
            services.RemoveAll<ICapPublisher>();
            services.AddSingleton(_mockCapPublisher.Object);
        });
    }

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
        await _redisContainer.StartAsync();
    }

    /// <inheritdoc />
    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgresContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
    }
}
