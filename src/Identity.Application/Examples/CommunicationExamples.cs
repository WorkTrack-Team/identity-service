namespace Identity.Application.Examples;

using Ardalis.GuardClauses;
using WorkTrack.Communication.Clients;

/// <summary>
/// Примеры использования WorkTrack.Communication для межсервисного взаимодействия.
/// </summary>
/// <remarks>
/// Этот файл содержит примеры кода для демонстрации возможностей WorkTrack.Communication.
/// В реальном проекте эти примеры можно удалить или использовать как референс.
/// </remarks>
public static class CommunicationExamples
{
    /// <summary>
    /// Пример 1: Использование HTTP клиента для GET запроса.
    /// </summary>
    /// <param name="httpClient">HTTP клиент WorkTrack.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронное выполнение.</returns>
    public static async Task Example1HttpGetAsync(IWorkTrackHttpClient httpClient, CancellationToken cancellationToken)
    {
        Guard.Against.Null(httpClient);

        // Создаем GET запрос
        // В реальном проекте используйте Service Discovery или конфигурацию для URL
#pragma warning disable S1075, CA2000 // URIs should not be hardcoded - это пример; HttpRequestMessage будет освобожден после SendAsync
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/users/123");
#pragma warning restore S1075, CA2000

        // Выполняем запрос с автоматическими повторами и Circuit Breaker
        HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _ = await response.Content.ReadAsStringAsync(cancellationToken);
            // Обрабатываем ответ
        }
    }

    /// <summary>
    /// Пример 2: Использование HTTP клиента для POST запроса с JSON телом.
    /// </summary>
    /// <param name="httpClient">HTTP клиент WorkTrack.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронное выполнение.</returns>
    public static async Task Example2HttpPostAsync(IWorkTrackHttpClient httpClient, CancellationToken cancellationToken)
    {
        Guard.Against.Null(httpClient);

        // Используем фабрику запросов для удобства
        // В реальном проекте используйте Service Discovery или конфигурацию для URL
#pragma warning disable S1075 // URIs should not be hardcoded - это пример
        HttpResponseMessage response = await httpClient.SendAsync(
            () => new HttpRequestMessage(HttpMethod.Post, "https://api.example.com/users")
            {
                Content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(new { Name = "John", Email = "john@example.com" }),
                    System.Text.Encoding.UTF8,
                    "application/json"),
            },
            cancellationToken);
#pragma warning restore S1075

        if (response.IsSuccessStatusCode)
        {
            // Обрабатываем успешный ответ
        }
    }

    /// <summary>
    /// Пример 3: Использование HTTP клиента с заголовками.
    /// </summary>
    /// <param name="httpClient">HTTP клиент WorkTrack.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронное выполнение.</returns>
    public static async Task Example3HttpWithHeadersAsync(IWorkTrackHttpClient httpClient, CancellationToken cancellationToken)
    {
        Guard.Against.Null(httpClient);

        // В реальном проекте используйте Service Discovery или конфигурацию для URL
#pragma warning disable S1075, CA2000 // URIs should not be hardcoded - это пример; HttpRequestMessage будет освобожден после SendAsync
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
#pragma warning restore S1075, CA2000
        request.Headers.Add("Authorization", "Bearer token123");
        request.Headers.Add("X-Custom-Header", "value");

        _ = await httpClient.SendAsync(request, cancellationToken);
        // Обрабатываем ответ
    }

    /// <summary>
    /// Пример 4: Использование gRPC клиента для вызова gRPC метода.
    /// </summary>
    /// <param name="grpcClient">gRPC клиент WorkTrack.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронное выполнение.</returns>
    /// <remarks>
    /// В реальном проекте замените на ваш gRPC клиент и типы.
    /// </remarks>
    public static async Task Example4GrpcCallAsync(IWorkTrackGrpcClient grpcClient, CancellationToken cancellationToken)
    {
        Guard.Against.Null(grpcClient);

        // Пример использования с гипотетическим gRPC клиентом:
        // var request = new GetUserRequest { UserId = "123" };
        // var response = await grpcClient.CallAsync(
        //     (req, options) => userServiceClient.GetUserAsync(req, options),
        //     request,
        //     cancellationToken);
        // // Обрабатываем ответ
        // Console.WriteLine($"User: {response.Name}");

        _ = grpcClient;
        await Task.CompletedTask;
    }

    /// <summary>
    /// Пример 5: Обработка ошибок при использовании HTTP клиента.
    /// </summary>
    /// <param name="httpClient">HTTP клиент WorkTrack.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, представляющая асинхронное выполнение.</returns>
    public static async Task Example5ErrorHandlingAsync(IWorkTrackHttpClient httpClient, CancellationToken cancellationToken)
    {
        Guard.Against.Null(httpClient);

        try
        {
            // В реальном проекте используйте Service Discovery или конфигурацию для URL
#pragma warning disable S1075, CA2000 // URIs should not be hardcoded - это пример; HttpRequestMessage будет освобожден после SendAsync
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
#pragma warning restore S1075, CA2000
            HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);

            // Проверяем статус ответа
            if (!response.IsSuccessStatusCode)
            {
                // Обрабатываем ошибку
                _ = await response.Content.ReadAsStringAsync(cancellationToken);
                // Логируем или обрабатываем ошибку
            }
        }
        catch (HttpRequestException ex)
        {
            // Обрабатываем сетевые ошибки
            // WorkTrack.Communication автоматически применяет Retry и Circuit Breaker
            // но некоторые ошибки все равно могут возникнуть
            // В реальном проекте логируйте исключение: logger.LogError(ex, "Failed to get data");
            _ = ex; // Заглушка для компилятора
        }
    }
}
