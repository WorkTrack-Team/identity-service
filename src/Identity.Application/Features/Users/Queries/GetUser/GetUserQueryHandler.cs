namespace Identity.Application.Features.Users.Queries.GetUser;

using Ardalis.GuardClauses;
using MapsterMapper;
using MediatR;
using DTOs;
using Domain.Interfaces;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Обрабатывает запрос на получение пользователя по ID.
/// </summary>
/// <param name="repository">Репозиторий для работы с пользователями.</param>
/// <param name="metrics">Сервис для записи метрик.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
public sealed class GetUserQueryHandler(
    IUserRepository repository,
    IWorkTrackMetrics metrics,
    IMapper mapper)
    : IRequestHandler<GetUserQuery, UserDto?>
{
    /// <inheritdoc />
    public async Task<UserDto?> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.Id);

        using IDisposable timer = metrics.RecordDuration("user.get.duration", new { operation = "get" });

        Domain.Entities.User? user = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (user is null)
        {
            metrics.IncrementCounter("user.get", new { status = "not_found" });
            return null;
        }

        metrics.IncrementCounter("user.get", new { status = "success" });

        return mapper.Map<UserDto>(user);
    }
}
