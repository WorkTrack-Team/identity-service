namespace Identity.Api.Installers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для системы интеграционных событий.
/// </summary>
internal sealed class EventsServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы для системы интеграционных событий.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Регистрация WorkTrack.Events выполняется в Program.cs через AddWorkTrackEvents
        // Этот Installer может быть использован для дополнительной настройки событий
        // если потребуется в будущем
    }
}
