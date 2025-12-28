namespace Identity.Application.DomainEventHandlers;

using Ardalis.GuardClauses;
using Domain.Authorization.Matrix;
using Domain.DomainEvents;
using MediatR;
using Serilog;

/// <summary>
/// Обработчик события добавления разрешения роли.
/// Инвалидирует кэш разрешений для всех пользователей с этой ролью.
/// </summary>
/// <param name="permissionMatrix">Матрица разрешений.</param>
/// <param name="logger">Логгер.</param>
public sealed class RolePermissionAddedEventHandler(
    IPermissionMatrix permissionMatrix,
    ILogger logger)
    : INotificationHandler<RolePermissionAddedEvent>
{
    /// <inheritdoc />
    public async Task Handle(RolePermissionAddedEvent notification, CancellationToken cancellationToken)
    {
        Guard.Against.Null(notification);
        try
        {
            await permissionMatrix.InvalidateRolePermissionsAsync(
                notification.RoleId,
                notification.TenantId,
                cancellationToken);

            logger.Debug(
                "Invalidated permission cache for users with role {RoleId} after permission {PermissionId} addition",
                notification.RoleId,
                notification.PermissionId);
        }
        catch (Exception ex)
        {
            logger.Error(
                ex,
                "Failed to invalidate permission cache for role {RoleId} after permission addition",
                notification.RoleId);
        }
    }
}
