namespace Identity.Application.DTOs;

/// <summary>
/// Данные разрешения.
/// </summary>
public sealed record PermissionDto(
    Guid Id,
    Guid TenantId,
    string Resource,
    string Action,
    string? Field,
    string? Description,
    string FullName,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
