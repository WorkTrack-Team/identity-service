namespace Identity.Infrastructure.Persistence.Configurations;

using System.Text.Json;
using Ardalis.GuardClauses;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using WorkTrack.Data.EntityFrameworkCore;

/// <summary>
/// Конфигурация EF Core для сущности User.
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Настраивает конфигурацию сущности User.
    /// </summary>
    /// <param name="builder">Построитель конфигурации.</param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        // Основные свойства
        builder.Property(u => u.Id).IsRequired();
        builder.Property(u => u.TenantId)
            .IsRequired()
            .HasColumnName("tenant_id");
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(u => u.KeycloakUserId)
            .HasMaxLength(255);
        builder.Property(u => u.IsActive).IsRequired();

        // Роли (хранятся как JSONB в PostgreSQL)
        builder.Ignore(u => u.RoleIds);
        builder.Property<HashSet<Guid>>("_roleIds")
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
        builder.HasIndex(u => new { u.TenantId, u.Email })
            .IsUnique()
            .HasDatabaseName("IX_Users_TenantId_Email");
        builder.HasIndex(u => new { u.TenantId, u.KeycloakUserId })
            .HasDatabaseName("IX_Users_TenantId_KeycloakUserId");
    }
}
