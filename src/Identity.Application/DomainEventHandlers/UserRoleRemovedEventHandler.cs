namespace Identity.Application.DomainEventHandlers;

using Ardalis.GuardClauses;
using Domain.Authorization.Matrix;
using Domain.DomainEvents;
using MediatR;
using Serilog;

/// <summary>
/// Обработчик события удаления роли у пользователя.
/// Инвалидирует кэш разрешений пользователя.
/// </summary>
/// <param name="permissionMatrix">Матрица разрешений.</param>
/// <param name="logger">Логгер.</param>
public sealed class UserRoleRemovedEventHandler(
    IPermissionMatrix permissionMatrix,
    ILogger logger)
    : INotificationHandler<UserRoleRemovedEvent>
{
    /// <inheritdoc />
    public async Task Handle(UserRoleRemovedEvent notification, CancellationToken cancellationToken)
    {
        Guard.Against.Null(notification);
        try
        {
            await permissionMatrix.InvalidateUserPermissionsAsync(
                notification.UserId,
                notification.TenantId,
                cancellationToken);

            logger.Debug(
                "Invalidated permission cache for user {UserId} after role {RoleId} removal",
                notification.UserId,
                notification.RoleId);
        }
        catch (Exception ex)
        {
            logger.Error(
                ex,
                "Failed to invalidate permission cache for user {UserId} after role removal",
                notification.UserId);
        }
    }
}
