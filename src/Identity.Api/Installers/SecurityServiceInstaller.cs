namespace Identity.Api.Installers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.Security.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для WorkTrack.Security.
/// </summary>
internal sealed class SecurityServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы WorkTrack.Security.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration) =>
        // Настройки автоматически читаются из конфигурации (WorkTrack:Security и Jwt) через ConfigureFromConfiguration()
        // RequireHttpsMetadata автоматически настраивается в зависимости от окружения (из ASPNETCORE_ENVIRONMENT)
        services.AddWorkTrackSecurity(configuration);
}
