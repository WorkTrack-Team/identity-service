namespace Identity.Infrastructure.Authorization;

using Ardalis.GuardClauses;
using Domain.Authorization.Matrix;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Persistence;

/// <summary>
/// Базовая реализация матрицы разрешений без кэширования.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
/// <param name="logger">Логгер.</param>
public sealed class PermissionMatrixCore(
    ApplicationDbContext dbContext,
    ILogger logger)
    : IPermissionMatrix
{
    /// <inheritdoc />
    public async Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);

        List<string> userPermissions = await GetUserPermissionsFromDatabaseAsync(userId, tenantId, cancellationToken);
        return userPermissions.AsReadOnly();
    }

    /// <inheritdoc />
    public Task InvalidateUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);

        // Базовая реализация не имеет кэша, поэтому ничего не делает
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task InvalidateRolePermissionsAsync(
        Guid roleId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(roleId);
        Guard.Against.Default(tenantId);

        // Базовая реализация не имеет кэша, поэтому ничего не делает
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task InvalidateTenantPermissionsAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(tenantId);

        // Базовая реализация не имеет кэша, поэтому ничего не делает
        return Task.CompletedTask;
    }

    /// <summary>
    /// Получает идентификаторы пользователей с указанной ролью.
    /// </summary>
    /// <param name="roleId">Идентификатор роли.</param>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список идентификаторов пользователей с указанной ролью.</returns>
    internal async Task<List<Guid>> GetUserIdsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(u => u.TenantId == tenantId
                && !u.IsDeleted
                && u.GetRoleIds().Contains(roleId))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Получает идентификаторы всех пользователей арендатора.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список идентификаторов всех пользователей арендатора.</returns>
    internal async Task<List<Guid>> GetUserIdsByTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(u => u.TenantId == tenantId && !u.IsDeleted)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);
    }

    private async Task<List<string>> GetUserPermissionsFromDatabaseAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        // Получаем пользователя с его ролями
        User? user = await GetUserWithRolesAsync(userId, tenantId, cancellationToken);
        if (user == null)
        {
            return [];
        }

        // Собираем идентификаторы разрешений из ролей
        HashSet<Guid> permissionIds = await CollectPermissionIdsAsync(user, tenantId, cancellationToken);
        if (permissionIds.Count == 0)
        {
            return [];
        }

        // Формируем список полных имен разрешений
        return await BuildPermissionNamesAsync(permissionIds, tenantId, userId, cancellationToken);
    }

    private async Task<User?> GetUserWithRolesAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        User? user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.TenantId == tenantId && !u.IsDeleted, cancellationToken);

        if (user == null)
        {
            logger.Warning("User {UserId} not found in tenant {TenantId}", userId, tenantId);
            return null;
        }

        if (!user.IsActive)
        {
            logger.Debug("User {UserId} is inactive, returning empty permissions", userId);
            return null;
        }

        HashSet<Guid> roleIds = user.GetRoleIds();
        if (roleIds.Count == 0)
        {
            logger.Debug("User {UserId} has no roles", userId);
            return null;
        }

        return user;
    }

    private async Task<HashSet<Guid>> CollectPermissionIdsAsync(User user, Guid tenantId, CancellationToken cancellationToken)
    {
        HashSet<Guid> roleIds = user.GetRoleIds();

        // Получаем все роли пользователя
        List<Role> roles = await dbContext.Roles
            .Where(r => roleIds.Contains(r.Id) && r.TenantId == tenantId && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        if (roles.Count == 0)
        {
            logger.Debug("No active roles found for user {UserId}", user.Id);
            return [];
        }

        // Собираем все идентификаторы разрешений из ролей (оптимизировано с UnionWith)
        HashSet<Guid> permissionIds = [];
        foreach (Role role in roles)
        {
            HashSet<Guid> rolePermissionIds = role.GetPermissionIds();
            permissionIds.UnionWith(rolePermissionIds);
        }

        if (permissionIds.Count == 0)
        {
            logger.Debug("No permissions found for user {UserId} roles", user.Id);
        }

        return permissionIds;
    }

    private async Task<List<string>> BuildPermissionNamesAsync(
        HashSet<Guid> permissionIds,
        Guid tenantId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        // Получаем все разрешения
        List<Permission> permissions = await dbContext.Permissions
            .Where(p => permissionIds.Contains(p.Id) && p.TenantId == tenantId && !p.IsDeleted)
            .ToListAsync(cancellationToken);

        // Формируем список полных имен разрешений
        var permissionNames = permissions
            .Select(p => p.FullName)
            .OrderBy(p => p)
            .ToList();

        logger.Debug("Retrieved {Count} permissions from database for user {UserId}", permissionNames.Count, userId);

        return permissionNames;
    }
}
