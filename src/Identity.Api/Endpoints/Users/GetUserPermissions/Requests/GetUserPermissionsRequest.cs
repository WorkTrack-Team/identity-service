namespace Identity.Api.Endpoints.Users.GetUserPermissions.Requests;

/// <summary>
/// Запрос для получения разрешений пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="TenantId">Идентификатор арендатора.</param>
internal sealed record GetUserPermissionsRequest(
    Guid UserId,
    Guid TenantId);
