namespace Identity.Application.DTOs;

/// <summary>
/// Данные пользователя.
/// </summary>
public sealed record UserDto(
    Guid Id,
    Guid TenantId,
    string Email,
    string FirstName,
    string LastName,
    string? KeycloakUserId,
    bool IsActive,
    IReadOnlyCollection<Guid> RoleIds,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
