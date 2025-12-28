namespace Identity.Infrastructure.Authorization;

using Domain.Authorization;
using Domain.Authorization.Matrix;
using Ardalis.GuardClauses;
using Serilog;

/// <summary>
/// Движок проверки доступа для Identity сервиса.
/// </summary>
/// <param name="permissionMatrix">Матрица разрешений.</param>
/// <param name="logger">Логгер.</param>
public sealed class AuthorizationEngine(
    IPermissionMatrix permissionMatrix,
    ILogger logger)
    : IAuthorizationEngine
{
    /// <inheritdoc />
    public async Task<bool> HasPermissionAsync(
        Guid userId,
        Guid tenantId,
        string permission,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);
        Guard.Against.NullOrWhiteSpace(permission);

        IReadOnlyCollection<string> userPermissions = await permissionMatrix.GetUserPermissionsAsync(
            userId,
            tenantId,
            cancellationToken);

        bool hasPermission = userPermissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

        logger.Debug(
            "Permission check for user {UserId} in tenant {TenantId}: permission '{Permission}' = {Result}",
            userId,
            tenantId,
            permission,
            hasPermission);

        return hasPermission;
    }

    /// <inheritdoc />
    public async Task<bool> HasAnyPermissionAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);
        Guard.Against.Null(permissions);

        var permissionList = permissions.ToList();
        if (permissionList.Count == 0)
        {
            return false;
        }

        IReadOnlyCollection<string> userPermissions = await permissionMatrix.GetUserPermissionsAsync(
            userId,
            tenantId,
            cancellationToken);

        bool hasAny = permissionList.Any(p =>
            userPermissions.Contains(p, StringComparer.OrdinalIgnoreCase));

        logger.Debug(
            "Any permission check for user {UserId} in tenant {TenantId}: {Count} permissions, result = {Result}",
            userId,
            tenantId,
            permissionList.Count,
            hasAny);

        return hasAny;
    }

    /// <inheritdoc />
    public async Task<bool> HasAllPermissionsAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);
        Guard.Against.Null(permissions);

        var permissionList = permissions.ToList();
        if (permissionList.Count == 0)
        {
            return true;
        }

        IReadOnlyCollection<string> userPermissions = await permissionMatrix.GetUserPermissionsAsync(
            userId,
            tenantId,
            cancellationToken);

        bool hasAll = permissionList.All(p =>
            userPermissions.Contains(p, StringComparer.OrdinalIgnoreCase));

        logger.Debug(
            "All permissions check for user {UserId} in tenant {TenantId}: {Count} permissions, result = {Result}",
            userId,
            tenantId,
            permissionList.Count,
            hasAll);

        return hasAll;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);

        return await permissionMatrix.GetUserPermissionsAsync(userId, tenantId, cancellationToken);
    }
}
