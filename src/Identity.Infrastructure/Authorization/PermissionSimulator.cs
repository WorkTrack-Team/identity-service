namespace Identity.Infrastructure.Authorization;

using Domain.Authorization;
using Domain.Authorization.Matrix;
using Domain.Entities;
using Domain.Interfaces;
using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Serilog;

/// <summary>
/// Реализация симулятора разрешений.
/// </summary>
/// <param name="permissionMatrix">Матрица разрешений.</param>
/// <param name="userRepository">Репозиторий пользователей.</param>
/// <param name="roleRepository">Репозиторий ролей.</param>
/// <param name="dbContext">Контекст базы данных.</param>
/// <param name="logger">Логгер.</param>
public sealed class PermissionSimulator(
    IPermissionMatrix permissionMatrix,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ApplicationDbContext dbContext,
    ILogger logger)
    : IPermissionSimulator
{
    /// <inheritdoc />
    public async Task<SimulationResult> SimulateByUserIdAsync(
        Guid userId,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);
        Guard.Against.Null(permissions);

        // Проверяем существование пользователя
        User? user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException($"User with id '{userId}' not found.");
        }

        if (user.TenantId != tenantId)
        {
            throw new InvalidOperationException($"User '{userId}' does not belong to tenant '{tenantId}'.");
        }

        // Получаем все разрешения пользователя
        IReadOnlyCollection<string> userPermissions = await permissionMatrix.GetUserPermissionsAsync(
            userId,
            tenantId,
            cancellationToken);

        return BuildSimulationResult(permissions, userPermissions, $"User {userId}");
    }

    /// <inheritdoc />
    public async Task<SimulationResult> SimulateByRoleIdsAsync(
        IEnumerable<Guid> roleIds,
        Guid tenantId,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(roleIds);
        Guard.Against.Default(tenantId);
        Guard.Against.Null(permissions);

        var roleIdList = roleIds.ToList();
        if (roleIdList.Count == 0)
        {
            throw new ArgumentException("At least one role ID must be provided.", nameof(roleIds));
        }

        // Проверяем существование всех ролей и собираем их разрешения
        HashSet<Guid> allPermissionIds = [];
        List<string> roleNames = [];

        foreach (Guid roleId in roleIdList)
        {
            Role? role = await roleRepository.GetByIdAsync(roleId, cancellationToken);
            if (role is null)
            {
                throw new InvalidOperationException($"Role with id '{roleId}' not found.");
            }

            if (role.TenantId != tenantId)
            {
                throw new InvalidOperationException($"Role '{roleId}' does not belong to tenant '{tenantId}'.");
            }

            roleNames.Add(role.Name);

            // Собираем идентификаторы разрешений из роли
            HashSet<Guid> rolePermissionIds = role.GetPermissionIds();
            allPermissionIds.UnionWith(rolePermissionIds);
        }

        // Получаем разрешения из репозитория
        List<string> rolePermissions = await GetPermissionNamesAsync(allPermissionIds, tenantId, cancellationToken);

        logger.Debug(
            "Simulated permissions for roles {RoleNames} in tenant {TenantId}: {Count} permissions",
            string.Join(", ", roleNames),
            tenantId,
            rolePermissions.Count);

        return BuildSimulationResult(permissions, rolePermissions, $"Roles: {string.Join(", ", roleNames)}");
    }

    private static SimulationResult BuildSimulationResult(
        IEnumerable<string> requestedPermissions,
        IReadOnlyCollection<string> userPermissions,
        string context)
    {
        var permissionList = requestedPermissions.ToList();
        Dictionary<string, bool> hasPermission = new ();
        Dictionary<string, string> explanations = new ();

        foreach (string permission in permissionList)
        {
            bool has = userPermissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
            hasPermission[permission] = has;

            explanations[permission] = has
                ? $"{context} has permission '{permission}'"
                : $"{context} does not have permission '{permission}'. Available permissions: {string.Join(", ", userPermissions)}";
        }

        return new SimulationResult(hasPermission, explanations, userPermissions);
    }

    private async Task<List<string>> GetPermissionNamesAsync(
        HashSet<Guid> permissionIds,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        if (permissionIds.Count == 0)
        {
            return [];
        }

        List<Permission> permissions = await dbContext.Permissions
            .Where(p => permissionIds.Contains(p.Id) && p.TenantId == tenantId && !p.IsDeleted)
            .ToListAsync(cancellationToken);

        return permissions
            .Select(p => p.FullName)
            .OrderBy(p => p)
            .ToList();
    }
}
