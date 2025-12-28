namespace Identity.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Interfaces;
using Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Репозиторий для работы с арендаторами.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class TenantRepository(ApplicationDbContext dbContext): ITenantRepository
{
    /// <inheritdoc />
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        return dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return dbContext.Tenants.AnyAsync(t => t.Slug == slug, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Tenant>> GetPagedAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tenants
            .OrderBy(t => t.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Tenants.CountAsync(cancellationToken);
    }
}
