namespace Identity.Infrastructure.Authorization;

using Domain.Authorization.Matrix;
using Ardalis.GuardClauses;
using Microsoft.Extensions.Caching.Distributed;
using Serilog;
using System.Text.Json;

/// <summary>
/// Декоратор для матрицы разрешений с кэшированием в Redis.
/// </summary>
/// <param name="core">Базовая реализация матрицы разрешений.</param>
/// <param name="cache">Распределенный кэш (Redis).</param>
/// <param name="logger">Логгер.</param>
public sealed class PermissionMatrix(
    PermissionMatrixCore core,
    IDistributedCache cache,
    ILogger logger)
    : IPermissionMatrix
{
    private const string _cacheKeyPrefix = "identity:permissions:";
    private static readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(15);
    private static readonly JsonSerializerOptions _jsonOptions = new () { WriteIndented = false };

    private static string GetCacheKey(Guid userId, Guid tenantId) =>
        $"{_cacheKeyPrefix}{tenantId}:{userId}";

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);

        string cacheKey = GetCacheKey(userId, tenantId);

        // Пытаемся получить из кэша
        string? cachedValue = await cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedValue))
        {
            try
            {
                List<string>? permissions = JsonSerializer.Deserialize<List<string>>(cachedValue, _jsonOptions);
                if (permissions != null && permissions.Count > 0)
                {
                    logger.Debug("Retrieved {Count} permissions from cache for user {UserId}", permissions.Count, userId);
                    return permissions.AsReadOnly();
                }
            }
            catch (JsonException ex)
            {
                logger.Warning(ex, "Failed to deserialize cached permissions for user {UserId}, fetching from database", userId);
            }
        }

        // Получаем из БД через базовую реализацию
        IReadOnlyCollection<string> userPermissions = await core.GetUserPermissionsAsync(userId, tenantId, cancellationToken);
        var userPermissionsList = userPermissions.ToList();

        // Сохраняем в кэш
        if (userPermissionsList.Count > 0)
        {
            string serialized = JsonSerializer.Serialize(userPermissionsList, _jsonOptions);
            DistributedCacheEntryOptions options = new ()
            {
                AbsoluteExpirationRelativeToNow = _cacheExpiration,
            };

            await cache.SetStringAsync(cacheKey, serialized, options, cancellationToken);
            logger.Debug("Cached {Count} permissions for user {UserId}", userPermissionsList.Count, userId);
        }

        return userPermissionsList.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task InvalidateUserPermissionsAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(userId);
        Guard.Against.Default(tenantId);

        string cacheKey = GetCacheKey(userId, tenantId);
        await cache.RemoveAsync(cacheKey, cancellationToken);

        logger.Information("Invalidated permission cache for user {UserId} in tenant {TenantId}", userId, tenantId);
    }

    /// <inheritdoc />
    public async Task InvalidateRolePermissionsAsync(
        Guid roleId,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(roleId);
        Guard.Against.Default(tenantId);

        // Получаем список пользователей через core (нужно добавить метод в core или использовать прямой доступ к БД)
        // Временно используем прямой доступ для получения userIds
        List<Guid> userIds = await GetUserIdsByRoleAsync(roleId, tenantId, cancellationToken);

        // Инвалидируем кэш для всех найденных пользователей (batch операция)
        if (userIds.Count > 0)
        {
            await InvalidateUserPermissionsBatchAsync(userIds, tenantId, cancellationToken);
        }

        logger.Information("Invalidated permission cache for {Count} users with role {RoleId} in tenant {TenantId}", userIds.Count, roleId, tenantId);
    }

    /// <inheritdoc />
    public async Task InvalidateTenantPermissionsAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Default(tenantId);

        // Получаем список пользователей через core
        List<Guid> userIds = await GetUserIdsByTenantAsync(tenantId, cancellationToken);

        // Инвалидируем кэш для всех найденных пользователей (batch операция)
        if (userIds.Count > 0)
        {
            await InvalidateUserPermissionsBatchAsync(userIds, tenantId, cancellationToken);
        }

        logger.Information("Invalidated permission cache for {Count} users in tenant {TenantId}", userIds.Count, tenantId);
    }

    private async Task<List<Guid>> GetUserIdsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken cancellationToken)
    {
        // Используем прямой доступ к БД через core (нужно добавить метод в PermissionMatrixCore)
        // Временно используем reflection или добавим метод в core
        // Для упрощения используем прямой доступ через ApplicationDbContext из core
        return await core.GetUserIdsByRoleAsync(roleId, tenantId, cancellationToken);
    }

    private async Task<List<Guid>> GetUserIdsByTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return await core.GetUserIdsByTenantAsync(tenantId, cancellationToken);
    }

    /// <summary>
    /// Инвалидирует кэш разрешений для множества пользователей (batch операция).
    /// </summary>
    private async Task InvalidateUserPermissionsBatchAsync(
        IEnumerable<Guid> userIds,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        // Создаем задачи для параллельной инвалидации
        IEnumerable<Task> tasks = userIds.Select(userId =>
            cache.RemoveAsync(GetCacheKey(userId, tenantId), cancellationToken));

        // Выполняем все операции параллельно
        await Task.WhenAll(tasks).ConfigureAwait(false);
    }
}
