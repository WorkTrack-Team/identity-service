namespace Identity.Application.Features.Users.Queries.GetUserPermissions;

using Ardalis.GuardClauses;
using Domain.Authorization;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обрабатывает запрос получения всех разрешений пользователя.
/// </summary>
/// <param name="authorizationEngine">Движок авторизации.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
public sealed class GetUserPermissionsQueryHandler(
    IAuthorizationEngine authorizationEngine,
    IWorkTrackMetrics metrics)
    : IRequestHandler<GetUserPermissionsQuery, IReadOnlyCollection<string>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyCollection<string>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.UserId);
        Guard.Against.Default(request.TenantId);

        using IDisposable timer = metrics.RecordDuration("user.permissions.get.duration", new { operation = "get_permissions" });

        try
        {
            IReadOnlyCollection<string> permissions = await authorizationEngine.GetUserPermissionsAsync(
                request.UserId,
                request.TenantId,
                cancellationToken);

            metrics.IncrementCounter("user.permissions.get", new { status = "success", count = permissions.Count });

            return permissions;
        }
        catch (Exception ex)
        {
            metrics.RecordException(ex, new { operation = "get_permissions", entity = "User" });
            metrics.IncrementCounter("user.permissions.get", new { status = "error" });
            throw;
        }
    }
}
