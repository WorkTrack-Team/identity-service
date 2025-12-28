namespace Identity.Application.Features.Users.Queries.ListUsers;

using Common.Models;
using Domain.Interfaces;
using DTOs;
using MapsterMapper;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обработчик запроса для получения списка пользователей.
/// </summary>
/// <param name="repository">Репозиторий пользователей.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="metrics">Метрики.</param>
public sealed class ListUsersQueryHandler(
    IUserRepository repository,
    IMapper mapper,
    IWorkTrackMetrics metrics)
    : IRequestHandler<ListUsersQuery, PagedResult<UserDto>>
{
    /// <inheritdoc />
    public async Task<PagedResult<UserDto>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        using IDisposable timer = metrics.RecordDuration("user.list.duration", new { operation = "list" });

        try
        {
            int totalCount = await repository.GetCountAsync(request.TenantId, cancellationToken);
            IReadOnlyList<Domain.Entities.User> users = await repository.GetPagedAsync(
                request.TenantId,
                request.Skip,
                request.Take,
                cancellationToken);

            IReadOnlyList<UserDto> userDtos = users
                .Select(mapper.Map<UserDto>)
                .ToList();

            metrics.IncrementCounter("user.list", new { status = "success" });

            return new PagedResult<UserDto>(
                userDtos,
                totalCount,
                request.PageNumber,
                request.PageSize);
        }
        catch (Exception)
        {
            metrics.IncrementCounter("user.list", new { status = "error" });
            throw;
        }
    }
}
