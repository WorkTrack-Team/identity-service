namespace Identity.UnitTests.Installers;

using FastEndpoints;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Identity.Api.Installers;
using Xunit;

/// <summary>
/// Unit тесты для ApiServiceInstaller.
/// </summary>
public sealed class ApiServiceInstallerTests
{
    /// <summary>
    /// Тест проверяет, что InstallServices регистрирует FastEndpoints.
    /// </summary>
    [Fact]
    public void InstallServices_ShouldRegisterFastEndpoints()
    {
        // Arrange
        var services = new ServiceCollection();
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "ASPNETCORE_ENVIRONMENT", "Development" },
            })
            .Build();
        var installer = new ApiServiceInstaller();

        // Act
        installer.InstallServices(services, configuration);

        // Assert
        services.Should().Contain(s => s.ServiceType == typeof(Config));
    }

    /// <summary>
    /// Тест проверяет, что InstallServices регистрирует CORS только в Development окружении.
    /// </summary>
    /// <param name="environment">Окружение приложения.</param>
    /// <param name="shouldRegisterCors">Ожидаемое значение регистрации CORS.</param>
    [Theory]
    [InlineData("Development", true)]
    [InlineData("Production", false)]
    [InlineData("Staging", false)]
    public void InstallServices_ShouldRegisterCorsOnlyInDevelopment(
        string environment,
        bool shouldRegisterCors)
    {
        // Arrange
        var services = new ServiceCollection();
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "ASPNETCORE_ENVIRONMENT", environment },
            })
            .Build();
        var installer = new ApiServiceInstaller();

        // Act
        installer.InstallServices(services, configuration);

        // Assert
        IEnumerable<ServiceDescriptor> corsServices = services.Where(s => s.ServiceType.Name.Contains("Cors"));
        if (shouldRegisterCors)
        {
            corsServices.Should().NotBeEmpty();
        }
        else
        {
            corsServices.Should().BeEmpty();
        }
    }
}
