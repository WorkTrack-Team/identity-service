using System.Globalization;
using System.Reflection;

using Identity.Api.DependencyInjection;
using Identity.Api.Services;
using Identity.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using WorkTrack.Events.DependencyInjection;
using WorkTrack.Localization.DependencyInjection;
using WorkTrack.Metrics.DependencyInjection;
using WorkTrack.Monitoring.DependencyInjection;
using WorkTrack.Security.DependencyInjection;
using WorkTrack.Security.Options;
using WorkTrack.ServiceFoundation.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Загружаем дополнительные файлы конфигурации
// Порядок важен: более поздние файлы переопределяют более ранние
builder.Configuration
    .AddJsonFile("appsettings.Serilog.json", optional: true, reloadOnChange: true)
    .AddJsonFile("appsettings.WorkTrack.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.Serilog.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.WorkTrack.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

builder.Host.UseSerilogFromConfiguration(builder.Configuration);

// Configure WorkTrack.ServiceFoundation
// Автоматически найдет и зарегистрирует все IServiceInstaller из указанных сборок
// Все настройки загружаются из конфигурации автоматически
builder.Services.AddWorkTrackFoundation(
    builder.Configuration,
    foundation =>
    {
        // Указываем сборки для поиска Installer'ов и обработчиков MediatR
        foundation.CommandHandlerAssemblies =
        [
            Assembly.GetExecutingAssembly(), // Для поиска Installer'ов из API
            typeof(ApplicationDbContext).Assembly, // Для поиска Installer'ов из Infrastructure
            typeof(Identity.Application.Features.Users.Commands.CreateUser.CreateUserCommand).Assembly, // Для поиска Handlers из Application
        ];

        // Все остальные настройки (Identity, HealthChecks, DomainEvents, Swagger)
        // загружаются автоматически из конфигурации через ConfigureFromConfiguration()
    });

builder.Services.AddWorkTrackMetrics(builder.Configuration);

// Configure WorkTrack.Localization
// ВАЖНО: Всегда вызываем AddWorkTrackLocalization, чтобы опции были зарегистрированы.
// Метод сам проверяет Enabled и не регистрирует сервисы, если локализация отключена.
// Это необходимо для корректной работы UseWorkTrackLocalization(), который читает опции из DI.
builder.Services.AddWorkTrackLocalization(builder.Configuration);

// Configure WorkTrack.Communication
// Автоматически настраивает клиенты для межсервисного взаимодействия из конфигурации
builder.Services.AddWorkTrackCommunication(builder.Configuration);

// Configure DotNetCore.CAP для интеграционных событий
// Настраиваем CAP с Kafka и PostgreSQL на основе конфигурации
// ВАЖНО: AddCap должен быть вызван ДО AddWorkTrackEvents, так как AddWorkTrackEvents использует ICapPublisher
string eventsBroker = builder.Configuration["WorkTrack:Events:Broker"] ?? "Kafka";
string eventsStorage = builder.Configuration["WorkTrack:Events:Storage"] ?? "PostgreSql";
string kafkaServers = builder.Configuration["WorkTrack:Events:Kafka:BootstrapServers"]
    ?? builder.Configuration["WorkTrack:Events:BrokerSettings:Kafka:Servers"]
    ?? "kafka:29092";
string postgresConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection string is required for CAP");

builder.Services.AddCap(options =>
{
    // Настройка PostgreSQL storage
    if (eventsStorage.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase))
    {
        options.UsePostgreSql(postgresOptions =>
        {
            postgresOptions.ConnectionString = postgresConnection;
            postgresOptions.Schema = "public";
        });
    }

    // Настройка Kafka transport
    if (eventsBroker.Equals("Kafka", StringComparison.OrdinalIgnoreCase))
    {
        options.UseKafka(kafkaOptions =>
        {
            // ВАЖНО: Servers должен быть строкой с адресами брокеров
            // Это основная настройка для подключения к Kafka
            kafkaOptions.Servers = kafkaServers;

            // Основные настройки Kafka (используются для producer и consumer)
            kafkaOptions.MainConfig.Add("allow.auto.create.topics", "true");

            // ВАЖНО: group.id - это consumer property, не добавляем его в MainConfig
            // MainConfig используется для producer, а group.id нужен только для consumer
            // CAP автоматически настроит consumer с правильным group.id при необходимости
        });
    }

    // Опции CAP
    string maxRetriesStr = builder.Configuration["WorkTrack:Events:RetryPolicy:MaxRetries"] ?? "5";
    options.FailedRetryCount = int.Parse(maxRetriesStr, CultureInfo.InvariantCulture);
    options.SucceedMessageExpiredAfter = 24 * 3600;
});

// Configure WorkTrack.Events
// Автоматически настраивает систему интеграционных событий из конфигурации
builder.Services.AddWorkTrackEvents(
    builder.Configuration,
    events =>
    {
        // Автоматическая регистрация обработчиков событий из указанных сборок
        events.HandlerAssemblies =
        [
            typeof(Identity.Domain.DomainEvents.UserCreatedEvent).Assembly
        ];

        // Все остальные настройки (Broker, Storage, RetryPolicy) загружаются
        // автоматически из конфигурации через ConfigureFromConfiguration()
        // См. appsettings.json -> WorkTrack:Events
    });

// Настройка Serilog из конфигурации
// ВАЖНО: Должно быть ПОСЛЕ регистрации всех сервисов, включая WorkTrack.Monitoring,
// чтобы scoped сервисы (ILogEventEnricher) могли быть корректно разрешены
builder.Host.UseSerilogFromConfiguration(builder.Configuration);

// Configure gRPC
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

// КРИТИЧНО: Удаляем LocalizationMiddleware из DI ПЕРЕД Build()
// Даже если локализация отключена, Scrutor или другие механизмы могут
// автоматически регистрировать все классы из сборок, включая middleware.
// Middleware НЕ должен регистрироваться в DI, а использоваться через UseMiddleware<T>()
// Используем строковое сравнение, так как LocalizationMiddleware теперь internal
// Удаляем ВСЕ возможные регистрации middleware перед Build
var descriptorsToRemove = builder.Services
    .Where(d => d.ServiceType?.FullName?.Contains("LocalizationMiddleware") == true ||
                 d.ImplementationType?.FullName?.Contains("LocalizationMiddleware") == true ||
                d.ServiceType?.Name?.Contains("LocalizationMiddleware") == true ||
                 d.ImplementationType?.Name?.Contains("LocalizationMiddleware") == true)
    .ToList();
foreach (ServiceDescriptor descriptor in descriptorsToRemove)
{
    builder.Services.Remove(descriptor);
}

WebApplication app = builder.Build();

// Автоматическое применение миграций при старте приложения
// ВАЖНО: Это должно быть ДО использования app, но ПОСЛЕ Build()
using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider services = scope.ServiceProvider;
    try
    {
        ApplicationDbContext context = services.GetRequiredService<ApplicationDbContext>();
        ILogger<Program> logger = services.GetRequiredService<ILogger<Program>>();

        // Проверяем, есть ли ожидающие миграции
        IEnumerable<string> pendingMigrations = await context.Database.GetPendingMigrationsAsync();
        IEnumerable<string> migrations = pendingMigrations as string[] ?? pendingMigrations.ToArray();

        logger.LogInformation(
            "Checking for pending migrations. Found {Count} pending migrations: {Migrations}",
            migrations.Count(),
            string.Join(", ", migrations));

        if (migrations.Any())
        {
            logger.LogInformation(
                "Applying {Count} pending migrations: {Migrations}",
                migrations.Count(),
                string.Join(", ", migrations));

            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully");
        }
        else
        {
            logger.LogInformation("No pending migrations to apply");
        }
    }
#pragma warning disable CA1031
    catch (Exception ex)
#pragma warning restore CA1031
    {
        ILogger<Program> logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while applying database migrations");
        // Не прерываем запуск приложения, если миграции не применились
        // В production это должно быть более строгим
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// WorkTrack Foundation middleware (Exception Handling, Swagger, Health Checks)
app.UseWorkTrackFoundation();

// WorkTrack Monitoring middleware (Prometheus, OpenTelemetry)
// Внутри вызывает UseWorkTrackMetrics(), поэтому не вызываем UseWorkTrackMetrics() отдельно
// Должен быть после UseWorkTrackFoundation, но до UseHttpsRedirection
app.UseWorkTrackMonitoring();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(cfg =>
    {
        cfg.DisplayRequestDuration(); // Показывать время выполнения запроса
        cfg.EnableTryItOutByDefault(); // Автоматически включать "Try it out"
        cfg.EnablePersistAuthorization(); // Сохранять авторизацию между перезагрузками
        cfg.EnableDeepLinking(); // Прямые ссылки на операции
        cfg.EnableFilter(); // Включить фильтр поиска
        cfg.ShowExtensions(); // Показывать расширения
        cfg.ShowCommonExtensions(); // Показывать общие расширения
        cfg.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List); // Раскрывать операции по умолчанию
    });
}

app.UseHttpsRedirection();

// WorkTrack Localization middleware (автоматическое определение культуры)
// Должен быть после UseHttpsRedirection, но до UseAuthentication
// Middleware теперь корректно работает со scoped сервисами через HttpContext.RequestServices
app.UseWorkTrackLocalization();

if (app.Environment.IsDevelopment())
{
    // CORS для разработки (разрешить все источники для удобства тестирования)
    // Регистрация CORS выполняется в ApiServiceInstaller
    app.UseCors();
}

// UseAuthentication теперь всегда регистрируется в AddWorkTrackSecurity,
// но вызывается только если JWT аутентификация включена
IOptions<WorkTrackSecurityOptions>? securityOptions = app.Services.GetService<IOptions<WorkTrackSecurityOptions>>();
if (securityOptions?.Value?.EnableJwtAuthentication == true)
{
    app.UseAuthentication();
}

app.UseWorkTrackSecurity();
app.UseAuthorization();

app.UseFastEndpoints();

// DotNetCore.CAP не требует вызова UseCap() в middleware pipeline
// CAP автоматически регистрирует необходимые сервисы и обработчики через AddCap()
// Публикация событий выполняется через ICapPublisher, подписка - через [CapSubscribe]

app.MapGrpcService<AuthorizationGrpcService>();

await app.RunAsync();

/// <summary>
/// Явное объявление Program для WebApplicationFactory в тестах.
/// В .NET 6+ с top-level statements Program - неявный класс,
/// поэтому WebApplicationFactory не может его найти без этого объявления.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1515:Make class internal", Justification = "Required to be public for WebApplicationFactory in tests")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "S1118:Utility classes should not have public constructors", Justification = "Required empty class for WebApplicationFactory")]
public partial class Program
{
}
