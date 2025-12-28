namespace Identity.Application.Common.Behaviors;

using MediatR;
using Serilog;

/// <summary>
/// Pipeline Behavior для автоматического логирования всех запросов и ответов.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger logger)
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

        logger.Debug(
            "Handling {RequestName} with {@Request}",
            requestName,
            request);

        try
        {
            TResponse response = await next();

            logger.Debug(
                "Handled {RequestName} successfully",
                requestName);

            return response;
        }
        catch (Exception ex)
        {
            logger.Error(
                ex,
                "Error handling {RequestName} with {@Request}",
                requestName,
                request);

            throw;
        }
    }
}
