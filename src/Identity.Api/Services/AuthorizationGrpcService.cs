namespace Identity.Api.Services;

using Ardalis.GuardClauses;
using Domain.Authorization;
using Grpc.Core;
using Contracts.Protos;
using Serilog;

/// <summary>
/// gRPC сервис для проверки доступа.
/// </summary>
/// <param name="authorizationEngine">Движок авторизации.</param>
/// <param name="logger">Логгер.</param>
internal sealed class AuthorizationGrpcService(
    IAuthorizationEngine authorizationEngine,
    ILogger logger)
    : AuthorizationFacade.AuthorizationFacadeBase
{
    /// <inheritdoc />
    public override async Task<HasPermissionResponse> HasPermission(
        HasPermissionRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.UserId);
        Guard.Against.NullOrWhiteSpace(request.TenantId);
        Guard.Against.NullOrWhiteSpace(request.Permission);

        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user_id format"));
        }

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            bool hasPermission = await authorizationEngine.HasPermissionAsync(
                userId,
                tenantId,
                request.Permission,
                context.CancellationToken);

            logger.Debug(
                "gRPC HasPermission: User {UserId}, Tenant {TenantId}, Permission {Permission}, Result {Result}",
                userId,
                tenantId,
                request.Permission,
                hasPermission);

            return new HasPermissionResponse { HasPermission = hasPermission };
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error in gRPC HasPermission");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<HasPermissionResponse> HasAnyPermission(
        HasAnyPermissionRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrWhiteSpace(request.UserId);
        Guard.Against.NullOrWhiteSpace(request.TenantId);
        Guard.Against.Null(request.Permissions);

        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user_id format"));
        }

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            bool hasAny = await authorizationEngine.HasAnyPermissionAsync(
                userId,
                tenantId,
                request.Permissions,
                context.CancellationToken);

            logger.Debug(
                "gRPC HasAnyPermission: User {UserId}, Tenant {TenantId}, Permissions {Count}, Result {Result}",
                userId,
                tenantId,
                request.Permissions.Count,
                hasAny);

            return new HasPermissionResponse { HasPermission = hasAny };
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error in gRPC HasAnyPermission");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<HasPermissionResponse> HasAllPermissions(
        HasAllPermissionsRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.UserId);
        Guard.Against.NullOrWhiteSpace(request.TenantId);
        Guard.Against.Null(request.Permissions);
        Guard.Against.Null(context);

        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user_id format"));
        }

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            bool hasAll = await authorizationEngine.HasAllPermissionsAsync(
                userId,
                tenantId,
                request.Permissions,
                context.CancellationToken);

            logger.Debug(
                "gRPC HasAllPermissions: User {UserId}, Tenant {TenantId}, Permissions {Count}, Result {Result}",
                userId,
                tenantId,
                request.Permissions.Count,
                hasAll);

            return new HasPermissionResponse { HasPermission = hasAll };
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error in gRPC HasAllPermissions");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }

    /// <inheritdoc />
    public override async Task<GetUserPermissionsResponse> GetUserPermissions(
        GetUserPermissionsRequest request,
        ServerCallContext context)
    {
        Guard.Against.Null(request);
        Guard.Against.Null(context);
        Guard.Against.NullOrWhiteSpace(request.UserId);
        Guard.Against.NullOrWhiteSpace(request.TenantId);

        if (!Guid.TryParse(request.UserId, out Guid userId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid user_id format"));
        }

        if (!Guid.TryParse(request.TenantId, out Guid tenantId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid tenant_id format"));
        }

        try
        {
            IReadOnlyCollection<string> permissions = await authorizationEngine.GetUserPermissionsAsync(
                userId,
                tenantId,
                context.CancellationToken);

            logger.Debug(
                "gRPC GetUserPermissions: User {UserId}, Tenant {TenantId}, Permissions {Count}",
                userId,
                tenantId,
                permissions.Count);

            var response = new GetUserPermissionsResponse();
            response.Permissions.AddRange(permissions);

            return response;
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error in gRPC GetUserPermissions");
            throw new RpcException(new Status(StatusCode.Internal, "Internal server error"));
        }
    }
}
