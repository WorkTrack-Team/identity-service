namespace Identity.Application.Mappings;

using Contracts.Events;
using DTOs;
using Domain.Entities;
using Mapster;

/// <summary>
/// Конфигурация маппинга для Mapster.
/// </summary>
public static class MappingConfig
{
    /// <summary>
    /// Настраивает маппинг для всех сущностей и DTOs.
    /// </summary>
    /// <param name="config">Конфигурация TypeAdapterConfig.</param>
    public static void ConfigureMappings(TypeAdapterConfig config)
    {
        Guard.Against.Null(config);
        ConfigureTenantMappings(config);
        ConfigureUserMappings(config);
        ConfigureRoleMappings(config);
        ConfigurePermissionMappings(config);
        ConfigureIntegrationEventMappings(config);
        // Маппинг из Application DTOs в API Response DTOs выполняется автоматически Mapster
        // для идентичных свойств, явная конфигурация не требуется
    }

    private static void ConfigureTenantMappings(TypeAdapterConfig config)
    {
        config.NewConfig<Tenant, TenantDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Slug, src => src.Slug)
            .Map(dest => dest.IsActive, src => src.IsActive)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt)
            .Map(dest => dest.CreatedBy, src => src.CreatedBy)
            .Map(dest => dest.UpdatedBy, src => src.UpdatedBy);
    }

    private static void ConfigureUserMappings(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.KeycloakUserId, src => src.KeycloakUserId)
            .Map(dest => dest.IsActive, src => src.IsActive)
            .Map(dest => dest.RoleIds, src => src.RoleIds)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt)
            .Map(dest => dest.CreatedBy, src => src.CreatedBy)
            .Map(dest => dest.UpdatedBy, src => src.UpdatedBy);
    }

    private static void ConfigureRoleMappings(TypeAdapterConfig config)
    {
        config.NewConfig<Role, RoleDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.IsSystem, src => src.IsSystem)
            .Map(dest => dest.PermissionIds, src => src.PermissionIds)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt)
            .Map(dest => dest.CreatedBy, src => src.CreatedBy)
            .Map(dest => dest.UpdatedBy, src => src.UpdatedBy);
    }

    private static void ConfigurePermissionMappings(TypeAdapterConfig config)
    {
        config.NewConfig<Permission, PermissionDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Resource, src => src.Resource)
            .Map(dest => dest.Action, src => src.Action)
            .Map(dest => dest.Field, src => src.Field)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.FullName, src => src.FullName)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.UpdatedAt, src => src.UpdatedAt)
            .Map(dest => dest.CreatedBy, src => src.CreatedBy)
            .Map(dest => dest.UpdatedBy, src => src.UpdatedBy);
    }

    private static void ConfigureIntegrationEventMappings(TypeAdapterConfig config)
    {
        // Tenant -> TenantCreatedIntegrationEvent
        config.NewConfig<Tenant, TenantCreatedIntegrationEvent>()
            .Map(dest => dest.TenantId, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Slug, src => src.Slug)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt);

        // User -> UserCreatedIntegrationEvent
        config.NewConfig<User, UserCreatedIntegrationEvent>()
            .Map(dest => dest.UserId, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.KeycloakUserId, src => src.KeycloakUserId)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt);

        // Role -> RoleCreatedIntegrationEvent
        config.NewConfig<Role, RoleCreatedIntegrationEvent>()
            .Map(dest => dest.RoleId, src => src.Id)
            .Map(dest => dest.TenantId, src => src.TenantId)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.IsSystem, src => src.IsSystem)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt);
    }

    // Маппинги из Application DTOs в API Response DTOs
    // Эти маппинги настраиваются динамически в API слое, так как Application слой не должен зависеть от API
    // Mapster автоматически маппит идентичные свойства, поэтому явная конфигурация не требуется
}
