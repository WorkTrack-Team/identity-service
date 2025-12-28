namespace Identity.Infrastructure.Persistence;

using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using WorkTrack.Data.Persistence;

/// <summary>
/// Контекст базы данных приложения.
/// </summary>
/// <param name="options">Параметры конфигурации контекста базы данных.</param>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : WorkTrackDbContext(options)
{
    /// <summary>
    /// Получает набор данных для арендаторов.
    /// </summary>
    public DbSet<Tenant> Tenants => Set<Tenant>();

    /// <summary>
    /// Получает набор данных для пользователей.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Получает набор данных для ролей.
    /// </summary>
    public DbSet<Role> Roles => Set<Role>();

    /// <summary>
    /// Получает набор данных для разрешений.
    /// </summary>
    public DbSet<Permission> Permissions => Set<Permission>();

    /// <summary>
    /// Настраивает модель данных.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Guard.Against.Null(modelBuilder);

        base.OnModelCreating(modelBuilder);

        // Применение конфигураций из текущей сборки
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
