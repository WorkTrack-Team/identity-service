namespace Identity.Application.DTOs;

/// <summary>
/// Данные роли.
/// </summary>
public sealed record RoleDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    bool IsSystem,
    IReadOnlyCollection<Guid> PermissionIds,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
