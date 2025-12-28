namespace Identity.FunctionalTests;

using Ardalis.GuardClauses;
using DotNetCore.CAP;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

/// <summary>
/// Расширения для настройки WebApplicationFactory для функциональных тестов.
/// </summary>
internal static class WebApplicationFactoryExtensions
{
    /// <summary>
    /// Настраивает WebApplicationFactory для функциональных тестов.
    /// </summary>
    /// <typeparam name="TEntryPoint">Точка входа приложения (обычно Program).</typeparam>
    /// <param name="factory">Фабрика веб-приложения.</param>
    /// <returns>Настроенная фабрика.</returns>
    public static WebApplicationFactory<TEntryPoint> ConfigureForFunctionalTests<TEntryPoint>(this WebApplicationFactory<TEntryPoint> factory)
        where TEntryPoint : class
    {
        Guard.Against.Null(factory);

        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Test");

            // Настраиваем сервисы для тестов
            builder.ConfigureServices(services =>
            {
                // Регистрируем мок для ICapPublisher, так как DotNetCore.CAP требует реальной БД и брокера
                // В функциональных тестах мы не используем реальную публикацию событий
                // Удаляем существующую регистрацию, если есть
                ServiceDescriptor? existingCapPublisher = services.FirstOrDefault(s => s.ServiceType == typeof(ICapPublisher));
                if (existingCapPublisher != null)
                {
                    services.Remove(existingCapPublisher);
                }

                var mockCapPublisher = new Mock<ICapPublisher>();
                services.AddSingleton(mockCapPublisher.Object);
            });
        });
    }
}
