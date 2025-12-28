namespace Identity.Api.Installers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.Monitoring.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для WorkTrack.Monitoring.
/// </summary>
internal sealed class MonitoringServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы WorkTrack.Monitoring.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration) =>
        // Настройки автоматически читаются из конфигурации (WorkTrack:Monitoring) через ConfigureFromConfiguration()
        services.AddWorkTrackMonitoring(configuration);
}
