namespace Identity.Api.DependencyInjection;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;

/// <summary>
/// Методы расширения для настройки Serilog.
/// </summary>
internal static class SerilogExtensions
{
    /// <summary>
    /// Настраивает Serilog из конфигурации appsettings.json.
    /// </summary>
    /// <param name="hostBuilder">Builder для настройки Host.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Builder для цепочки вызовов.</returns>
    /// <remarks>
    /// UseSerilog() автоматически регистрирует Serilog в DI контейнере.
    /// Не требуется дополнительный вызов AddSerilog().
    /// </remarks>
    public static IHostBuilder UseSerilogFromConfiguration(
        this IHostBuilder hostBuilder,
        IConfiguration configuration)
    {
        return hostBuilder.UseSerilog(
            (context, services, loggerConfiguration) =>
            {
                // Читаем конфигурацию из appsettings.json
                // Все настройки (включая Async sink для Elasticsearch) загружаются из конфигурации
                loggerConfiguration.ReadFrom.Configuration(context.Configuration);

                // ReadFrom.Services НЕ используем, так как он пытается разрешить scoped сервисы (ILogEventEnricher)
                // из root provider при старте приложения, что приводит к ошибке.
                // Enrichers из WorkTrack.Monitoring будут работать через встроенные механизмы Serilog
                // при наличии scoped context (HTTP request)
            },
            preserveStaticLogger: false,
            writeToProviders: false);
    }
}
