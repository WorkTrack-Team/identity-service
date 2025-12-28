namespace Identity.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Interfaces;
using Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Репозиторий для работы с разрешениями.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class PermissionRepository(ApplicationDbContext dbContext): IPermissionRepository
{
    /// <inheritdoc />
    public Task AddAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions.AddAsync(permission, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid tenantId, string resource, string action, string? field, CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions.AnyAsync(
            p => p.TenantId == tenantId
                && p.Resource == resource
                && p.Action == action
                && p.Field == field,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Permission>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await dbContext.Permissions
            .Where(p => p.TenantId == tenantId)
            .OrderBy(p => p.Resource)
            .ThenBy(p => p.Action)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return dbContext.Permissions.CountAsync(p => p.TenantId == tenantId, cancellationToken);
    }
}
