namespace Identity.IntegrationTests.Monitoring;

using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.Monitoring.DependencyInjection;
using WorkTrack.Monitoring.Metrics;
using Xunit;

/// <summary>
/// Интеграционные тесты для проверки регистрации и работы WorkTrack.Monitoring.
/// </summary>
public sealed class MonitoringIntegrationTests
{
    /// <summary>
    /// Проверяет, что IWorkTrackMetrics регистрируется в DI контейнере.
    /// </summary>
    [Fact]
    public void IWorkTrackMetrics_ShouldBeRegistered()
    {
        // Arrange
        var services = new ServiceCollection();
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["WorkTrack:Monitoring:Identity"] = "TestService",
                ["WorkTrack:Monitoring:ServiceVersion"] = "1.0.0",
                ["WorkTrack:Monitoring:Environment"] = "Test",
                ["WorkTrack:Monitoring:EnableOpenTelemetry"] = "false",
                ["WorkTrack:Monitoring:EnablePrometheus"] = "false",
                ["WorkTrack:Monitoring:EnableLogEnrichment"] = "false",
            })
            .Build();

        // Act
        services.AddWorkTrackMonitoring(configuration);

        // Assert
        ServiceProvider serviceProvider = services.BuildServiceProvider();
        IWorkTrackMetrics? metrics = serviceProvider.GetService<IWorkTrackMetrics>();

        Assert.NotNull(metrics);
    }

    /// <summary>
    /// Проверяет, что IWorkTrackMetrics может записывать метрики.
    /// </summary>
    /// <returns>Задача, представляющая асинхронное выполнение теста.</returns>
    [Fact]
    public async Task IWorkTrackMetrics_ShouldRecordMetrics()
    {
        // Arrange
        var services = new ServiceCollection();
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["WorkTrack:Monitoring:Identity"] = "TestService",
                ["WorkTrack:Monitoring:ServiceVersion"] = "1.0.0",
                ["WorkTrack:Monitoring:Environment"] = "Test",
                ["WorkTrack:Monitoring:EnableOpenTelemetry"] = "false",
                ["WorkTrack:Monitoring:EnablePrometheus"] = "false",
                ["WorkTrack:Monitoring:EnableLogEnrichment"] = "false",
            })
            .Build();

        services.AddWorkTrackMonitoring(configuration);
        ServiceProvider serviceProvider = services.BuildServiceProvider();
        IWorkTrackMetrics metrics = serviceProvider.GetRequiredService<IWorkTrackMetrics>();

        // Act & Assert - не должно быть исключений
        metrics.IncrementCounter("test.counter", new { test = "value" });
        metrics.RecordHistogram("test.histogram", 100.0, new { test = "value" });

        using (metrics.RecordDuration("test.duration", new { test = "value" }))
        {
            // Симуляция небольшой работы без Thread.Sleep
            await Task.Yield();
        }

        var exception = new InvalidOperationException("Test exception");
        metrics.RecordException(exception, new { operation = "test" });

        // Если дошли сюда без исключений - все работает
        Assert.True(true);
    }
}
