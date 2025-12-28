namespace Identity.Application.Installers;

using Common.Behaviors;
using Features.Users.Commands.CreateUser;
using Mappings;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkTrack.ServiceFoundation.Installers;

/// <summary>
/// Установщик сервисов для Application слоя.
/// </summary>
public sealed class ApplicationServiceInstaller : ServiceInstallerBase
{
    /// <summary>
    /// Устанавливает сервисы Application слоя.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    protected override void InstallServicesInternal(IServiceCollection services, IConfiguration configuration)
    {
        // Handlers и Validators регистрируются автоматически через MediatR и FluentValidation
        // в AddWorkTrackFoundation, если указать сборку Application в CommandHandlerAssemblies

        // Регистрация Mapster
        var typeAdapterConfig = new TypeAdapterConfig();
        MappingConfig.ConfigureMappings(typeAdapterConfig);
        services.AddSingleton(typeAdapterConfig);
        services.AddScoped<IMapper>(sp => new Mapper(typeAdapterConfig));

        // Регистрация MediatR Pipeline Behaviors
        // Порядок важен: Logging -> Metrics -> Validation -> Handler
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(MetricsBehavior<,>));

        // Регистрация оркестраторов
        services.AddScoped<IUserCreationOrchestrator, UserCreationOrchestrator>();

        // Примеры регистрации HTTP/gRPC клиентов закомментированы
        // Раскомментируйте при необходимости интеграции с внешними сервисами
        // services.AddWorkTrackHttpClient<ExternalService>(...);
        // services.AddWorkTrackGrpcClient<GrpcService>(...);
    }
}
