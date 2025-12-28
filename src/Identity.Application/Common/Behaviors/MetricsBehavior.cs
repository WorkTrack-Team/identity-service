namespace Identity.Application.Common.Behaviors;

using MediatR;
using WorkTrack.Monitoring.Metrics;
using Metrics;

/// <summary>
/// Pipeline Behavior для автоматической записи метрик для всех запросов.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public sealed class MetricsBehavior<TRequest, TResponse>(
    IWorkTrackMetrics metrics)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        string requestName = typeof(TRequest).Name;
        string metricName = GetMetricName(requestName);
        var operation = OperationType.FromRequestName(requestName);
        var entity = EntityType.FromRequestName(requestName);

        using IDisposable? timer = metrics.RecordDuration(
            $"{metricName}.duration",
            new { operation = operation.Value });

        try
        {
            TResponse response = await next();

            metrics.IncrementCounter(
                $"{metricName}.success",
                MetricTags.SuccessStatus);

            return response;
        }
        catch (Exception ex)
        {
            metrics.RecordException(
                ex,
                new { operation = operation.Value, entity = entity.Value });

            metrics.IncrementCounter(
                $"{metricName}.error",
                MetricTags.ErrorStatus);

            throw;
        }
    }

    private static string GetMetricName(string requestName)
    {
        // Преобразует CreateUserCommand -> user.create
        // GetUserQuery -> user.get
        string name = requestName
            .Replace("Command", string.Empty)
            .Replace("Query", string.Empty);

        // Конвертируем PascalCase в snake_case
        return ConvertToSnakeCase(name);
    }

    private static string ConvertToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var result = new System.Text.StringBuilder();
        result.Append(char.ToLowerInvariant(input[0]));

        for (int i = 1; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]))
            {
                result.Append('.');
                result.Append(char.ToLowerInvariant(input[i]));
            }
            else
            {
                result.Append(input[i]);
            }
        }

        return result.ToString();
    }
}