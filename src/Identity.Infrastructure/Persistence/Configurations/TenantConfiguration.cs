namespace Identity.Infrastructure.Persistence.Configurations;

using Ardalis.GuardClauses;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkTrack.Data.EntityFrameworkCore;

/// <summary>
/// Конфигурация EF Core для сущности Tenant.
/// </summary>
public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    /// <summary>
    /// Настраивает конфигурацию сущности Tenant.
    /// </summary>
    /// <param name="builder">Построитель конфигурации.</param>
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("Tenants");
        builder.HasKey(t => t.Id);

        // Основные свойства
        builder.Property(t => t.Id).IsRequired();
        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(t => t.Slug)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.IsActive).IsRequired();

        // Аудит
        builder.EnableWorkTrackAudit();

        // Мягкое удаление
        builder.EnableSoftDelete();

        // Индексы
        builder.HasIndex(t => t.Slug)
            .IsUnique()
            .HasDatabaseName("IX_Tenants_Slug");
    }
}
