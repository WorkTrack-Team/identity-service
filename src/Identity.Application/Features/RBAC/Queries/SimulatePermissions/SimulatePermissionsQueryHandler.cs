namespace Identity.Application.Features.RBAC.Queries.SimulatePermissions;

using Ardalis.GuardClauses;
using Domain.Authorization;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для симуляции разрешений.
/// </summary>
/// <param name="simulator">Симулятор разрешений.</param>
/// <param name="metrics">Метрики.</param>
public sealed class SimulatePermissionsQueryHandler(
    IPermissionSimulator simulator,
    IWorkTrackMetrics metrics)
    : IRequestHandler<SimulatePermissionsQuery, SimulationResult>
{
    /// <inheritdoc />
    public async Task<SimulationResult> Handle(SimulatePermissionsQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.Default(request.TenantId);
        Guard.Against.Null(request.Permissions);

        using IDisposable timer = metrics.RecordDuration("permission.simulate.duration", new { operation = "simulate" });

        try
        {
            SimulationResult result;

            if (request.UserId.HasValue)
            {
                result = await simulator.SimulateByUserIdAsync(
                    request.UserId.Value,
                    request.TenantId,
                    request.Permissions,
                    cancellationToken);
            }
            else if (request.RoleIds is not null)
            {
                var roleIds = request.RoleIds.ToList();
                if (roleIds.Count == 0)
                {
                    throw new ArgumentException("Either UserId or at least one RoleId must be provided.", nameof(request));
                }

                result = await simulator.SimulateByRoleIdsAsync(
                    roleIds,
                    request.TenantId,
                    request.Permissions,
                    cancellationToken);
            }
            else
            {
                throw new ArgumentException("Either UserId or RoleIds must be provided.", nameof(request));
            }

            metrics.IncrementCounter("permission.simulate", new { status = "success" });

            return result;
        }
        catch (Exception)
        {
            metrics.IncrementCounter("permission.simulate", new { status = "error" });
            throw;
        }
    }
}
