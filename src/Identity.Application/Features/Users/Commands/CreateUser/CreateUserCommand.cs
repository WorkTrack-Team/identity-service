namespace Identity.Application.Features.Users.Commands.CreateUser;

using MediatR;
using DTOs;

/// <summary>
/// Команда для создания нового пользователя.
/// </summary>
public sealed record CreateUserCommand(
    Guid TenantId,
    string Email,
    string FirstName,
    string LastName,
    string? KeycloakUserId = null)
    : IRequest<UserDto>;
