namespace Identity.Application.DTOs;

/// <summary>
/// Данные арендатора.
/// </summary>
public sealed record TenantDto(
    Guid Id,
    string Name,
    string Slug,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
