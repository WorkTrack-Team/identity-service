using Ardalis.GuardClauses;
using Identity.Infrastructure.Authorization;

using Microsoft.Extensions.Caching.Distributed;

using Serilog;

namespace Identity.Infrastructure.Installers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Domain.Authorization;
using Domain.Authorization.Matrix;
using Domain.Interfaces;

using Metrics;
using Microsoft.Extensions.Options;
using Persistence;
using Persistence.Repositories;
using Refit;
using WorkTrack.Data.DependencyInjection;
using WorkTrack.Metrics.Database;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для Infrastructure слоя.
/// Наследуется от ServiceInstallerBase для использования Template Method паттерна.
/// Автоматически регистрируется через AddWorkTrackFoundation.
/// </summary>
public class InfrastructureServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Infrastructure слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Регистрация WorkTrack.Data с ApplicationDbContext
        // Настройки автоматически читаются из конфигурации (WorkTrack:Data) через ConfigureFromConfiguration()
        services.AddWorkTrackData<ApplicationDbContext>(
            configuration,
            options =>
            {
                // Переопределяем KeyPrefix из Identity, если не указан в конфиге
                // ВАЖНО: Ключ конфигурации "WorkTrack:Identity" должен оставаться "Identity"
                // (не заменяться на имя сервиса), только значение должно быть именем сервиса
                if (string.IsNullOrWhiteSpace(options.CachedRepositoryOptions.KeyPrefix))
                {
                    // Пытаемся получить Identity из конфигурации (ключ всегда "Identity")
                    string? serviceName = configuration["WorkTrack:Identity"];
                    options.CachedRepositoryOptions.KeyPrefix = serviceName ?? "Identity";
                }
            },
            dbContextOptions =>
            {
                // Дополнительная настройка DbContext из конфигурации
                if (configuration.GetValue("WorkTrack:Data:EnableSensitiveDataLogging", false))
                {
                    dbContextOptions.EnableSensitiveDataLogging();
                }

                if (configuration.GetValue("WorkTrack:Data:EnableDetailedErrors", false))
                {
                    dbContextOptions.EnableDetailedErrors();
                }
            });

        // Регистрация репозиториев
        // Обычный репозиторий (без кэширования)
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();

        // Регистрация Keycloak интеграции
        Guard.Against.Null(configuration);
        services.Configure<Keycloak.KeycloakOptions>(configuration.GetSection("Keycloak"));

        // Регистрируем базовый Refit клиент для получения токенов
        services.AddRefitClient<Keycloak.IKeycloakApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                Keycloak.KeycloakOptions options = sp.GetRequiredService<IOptions<Keycloak.KeycloakOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(options.BaseUrl))
                {
                    client.BaseAddress = new Uri(options.BaseUrl);
                }
            });

        // Регистрируем именованный HttpClient для KeycloakService (для аутентифицированных запросов)
        services.AddHttpClient(nameof(Keycloak.KeycloakService))
            .ConfigureHttpClient((sp, client) =>
            {
                Keycloak.KeycloakOptions options = sp.GetRequiredService<IOptions<Keycloak.KeycloakOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(options.BaseUrl))
                {
                    client.BaseAddress = new Uri(options.BaseUrl);
                }
            });

        services.AddScoped<Keycloak.KeycloakApiFactory>();
        services.AddScoped<Keycloak.KeycloakService>();

        // Регистрация Authorization Engine и Permission Matrix
        // Сначала регистрируем базовую реализацию
        services.AddScoped<PermissionMatrixCore>();

        // Затем регистрируем декоратор с кэшированием
        services.AddScoped<IPermissionMatrix>(sp =>
        {
            PermissionMatrixCore core = sp.GetRequiredService<PermissionMatrixCore>();
            IDistributedCache cache = sp.GetRequiredService<IDistributedCache>();
            ILogger logger = sp.GetRequiredService<ILogger>();
            return new PermissionMatrix(core, cache, logger);
        });

        services.AddScoped<IAuthorizationEngine, AuthorizationEngine>();

        // Регистрация Permission Simulator
        services.AddScoped<IPermissionSimulator, PermissionSimulator>();

        // Регистрация сервиса синхронизации пользователей
        // Если Keycloak настроен, используем KeycloakUserSynchronizationService, иначе NullUserSynchronizationService
        IConfigurationSection keycloakSection = configuration.GetSection("Keycloak");
        if (keycloakSection.Exists() && !string.IsNullOrWhiteSpace(keycloakSection["BaseUrl"]))
        {
            services.AddScoped<IUserSynchronizationService, Keycloak.KeycloakUserSynchronizationService>();
        }
        else
        {
            services.AddScoped<IUserSynchronizationService, Keycloak.NullUserSynchronizationService>();
        }

        // Пример кэшированного репозитория доступен в CachedWeatherForecastRepository
        // Для использования замените строку выше на:
        // services.AddScoped<Domain.Interfaces.ICachedWeatherForecastRepository, Persistence.Repositories.CachedWeatherForecastRepository>();

        // Регистрация провайдера для метрик базы данных
        // Позволяет получать реальное количество активных подключений к БД
        services.AddScoped<IDatabaseConnectionProvider, EfCoreDatabaseConnectionProvider>();

        // Регистрация Health Checks
        const string databaseTag = "ready";
        services.AddHealthChecks()
            .AddCheck<HealthChecks.DatabaseHealthCheck>("database", tags: [databaseTag]);
    }
}
