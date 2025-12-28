namespace Identity.Application.Features.Users.Queries.GetUserPermissions;

using MediatR;

/// <summary>
/// Запрос для получения всех разрешений пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="TenantId">Идентификатор арендатора.</param>
public sealed record GetUserPermissionsQuery(
    Guid UserId,
    Guid TenantId)
    : IRequest<IReadOnlyCollection<string>>;
