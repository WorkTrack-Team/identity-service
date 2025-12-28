namespace Identity.Infrastructure.Persistence.Configurations;

using Ardalis.GuardClauses;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkTrack.Data.EntityFrameworkCore;

/// <summary>
/// Конфигурация EF Core для сущности Permission.
/// </summary>
public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    /// <summary>
    /// Настраивает конфигурацию сущности Permission.
    /// </summary>
    /// <param name="builder">Построитель конфигурации.</param>
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("Permissions");
        builder.HasKey(p => p.Id);

        // Основные свойства
        builder.Property(p => p.Id).IsRequired();
        builder.Property(p => p.TenantId)
            .IsRequired()
            .HasColumnName("tenant_id");
        builder.Property(p => p.Resource)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(p => p.Action)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(p => p.Field)
            .HasMaxLength(100);
        builder.Property(p => p.Description)
            .HasMaxLength(500);

        // Аудит
        builder.EnableWorkTrackAudit();

        // Мягкое удаление
        builder.EnableSoftDelete();

        // Многоарендность
        builder.HasTenantId();

        // Индексы
        builder.HasIndex(p => new { p.TenantId, p.Resource, p.Action, p.Field })
            .IsUnique()
            .HasDatabaseName("IX_Permissions_TenantId_Resource_Action_Field");
    }
}
