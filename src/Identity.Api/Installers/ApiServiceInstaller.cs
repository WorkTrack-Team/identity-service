namespace Identity.Api.Installers;

using Ardalis.GuardClauses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для API слоя.
/// </summary>
internal sealed class ApiServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы API слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        Guard.Against.Null(configuration);

        // Регистрация FastEndpoints вместо контроллеров
        services.AddFastEndpoints();

        // CORS только для Development окружения
        string environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";
        if (environment == "Development")
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });
        }
    }
}
