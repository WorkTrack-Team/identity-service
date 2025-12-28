namespace Identity.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Interfaces;
using Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Репозиторий для работы с ролями.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class RoleRepository(ApplicationDbContext dbContext): IRoleRepository
{
    /// <inheritdoc />
    public Task AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles.AddAsync(role, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles.AnyAsync(r => r.TenantId == tenantId && r.Name == name, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Role>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles.CountAsync(r => r.TenantId == tenantId, cancellationToken);
    }
}
