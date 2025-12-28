namespace Identity.Api.Endpoints.Users.GetUserPermissions;

/// <summary>
/// Ответ с разрешениями пользователя.
/// </summary>
/// <param name="Permissions">Список разрешений пользователя.</param>
internal sealed record GetUserPermissionsResponse(
    IReadOnlyCollection<string> Permissions);
