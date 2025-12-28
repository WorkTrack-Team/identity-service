namespace Identity.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Interfaces;
using Persistence;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Репозиторий для работы с пользователями.
/// </summary>
/// <param name="dbContext">Контекст базы данных.</param>
public sealed class UserRepository(ApplicationDbContext dbContext): IUserRepository
{
    /// <inheritdoc />
    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.AddAsync(user, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.AnyAsync(u => u.TenantId == tenantId && u.Email == email, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<User>> GetPagedAsync(Guid tenantId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.Email)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> GetCountAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.CountAsync(u => u.TenantId == tenantId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
