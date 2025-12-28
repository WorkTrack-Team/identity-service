using Identity.Domain.Entities;

using WorkTrack.Localization.Localization;

namespace Identity.Application.Features.Users.Commands.CreateUser;

using Ardalis.GuardClauses;
using Mapster;
using MapsterMapper;
using MediatR;
using DTOs;
using Contracts.Events;
using WorkTrack.Data.UnitOfWork;
using WorkTrack.Events;

/// <summary>
/// Обрабатывает команду создания нового пользователя.
/// </summary>
/// <param name="orchestrator">Оркестратор для координации создания пользователя.</param>
/// <param name="unitOfWork">Unit of Work для управления транзакциями.</param>
/// <param name="mapper">Маппер для преобразования сущностей в DTOs.</param>
/// <param name="localizationProvider">Провайдер локализации.</param>
/// <param name="eventPublisher">Публикатор интеграционных событий.</param>
public sealed class CreateUserCommandHandler(
    IUserCreationOrchestrator orchestrator,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILocalizationProvider? localizationProvider = null,
    IIntegrationEventPublisher? eventPublisher = null)
    : IRequestHandler<CreateUserCommand, UserDto>
{
    /// <inheritdoc />
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Guard.Against.Null(request);
        Guard.Against.NullOrEmpty(request.TenantId);
        Guard.Against.NullOrWhiteSpace(request.Email);
        Guard.Against.NullOrWhiteSpace(request.FirstName);
        Guard.Against.NullOrWhiteSpace(request.LastName);

        try
        {
            // Используем orchestrator для координации всех операций создания пользователя
            User user = await orchestrator.CreateUserAsync(
                request.TenantId,
                request.Email,
                request.FirstName,
                request.LastName,
                request.KeycloakUserId,
                cancellationToken);

            // Публикуем интеграционное событие в рамках транзакции (Outbox pattern)
            if (eventPublisher is not null)
            {
                // Используем Mapster для маппинга из доменной сущности в интеграционное событие
                var integrationEvent = user.Adapt<UserCreatedIntegrationEvent>();
                await eventPublisher.PublishAsync(integrationEvent, cancellationToken);
            }

            // Сохраняем изменения
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<UserDto>(user);
        }
        catch (InvalidOperationException)
        {
            // Пробрасываем доменные исключения как есть
            throw;
        }
        catch (Exception ex)
        {
            // Локализованные сообщения для неожиданных ошибок
            string message = localizationProvider?.GetString("Errors.UserCreationFailed", request.Email)
                ?? $"Failed to create user with email '{request.Email}'.";
            throw new InvalidOperationException(message, ex);
        }
    }
}
