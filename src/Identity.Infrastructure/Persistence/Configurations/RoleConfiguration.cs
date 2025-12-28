namespace Identity.Infrastructure.Persistence.Configurations;

using System.Text.Json;
using Ardalis.GuardClauses;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkTrack.Data.EntityFrameworkCore;

/// <summary>
/// Конфигурация EF Core для сущности Role.
/// </summary>
public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    /// <summary>
    /// Настраивает конфигурацию сущности Role.
    /// </summary>
    /// <param name="builder">Построитель конфигурации.</param>
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("Roles");
        builder.HasKey(r => r.Id);

        // Основные свойства
        builder.Property(r => r.Id).IsRequired();
        builder.Property(r => r.TenantId)
            .IsRequired()
            .HasColumnName("tenant_id");
        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(r => r.Description)
            .HasMaxLength(500);
        builder.Property(r => r.IsSystem).IsRequired();

        // Разрешения (хранятся как JSONB в PostgreSQL)
        builder.Ignore(r => r.PermissionIds);
        builder.Property<HashSet<Guid>>("_permissionIds")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<HashSet<Guid>>(v, (JsonSerializerOptions?)null) ?? new HashSet<Guid>())
            .HasColumnType("jsonb");

        // Аудит
        builder.EnableWorkTrackAudit();

        // Мягкое удаление
        builder.EnableSoftDelete();

        // Многоарендность
        builder.HasTenantId();

        // Индексы
        builder.HasIndex(r => new { r.TenantId, r.Name })
            .IsUnique()
            .HasDatabaseName("IX_Roles_TenantId_Name");
    }
}
