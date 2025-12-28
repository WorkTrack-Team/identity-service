namespace Identity.Application.Features.Users.Queries.GetUser;

using MediatR;
using DTOs;

/// <summary>
/// Запрос для получения пользователя по ID.
/// </summary>
public sealed record GetUserQuery(Guid Id)
    : IRequest<UserDto?>;
