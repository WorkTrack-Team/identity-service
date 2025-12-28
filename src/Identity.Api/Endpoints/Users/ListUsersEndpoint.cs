namespace Identity.Api.Endpoints.Users;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.Common.Models;
using Application.DTOs;
using Identity.Application.Features.Users.Queries.ListUsers;

/// <summary>
/// API endpoint для получения списка пользователей.
/// </summary>
internal sealed class ListUsersEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<ListUsersRequest, ListUsersResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/users");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает список пользователей";
            s.Description = "Возвращает список пользователей с пагинацией для указанного tenant";
            s.Responses[200] = "Список пользователей успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListUsersRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ListUsersQuery(request.TenantId, request.PageNumber, request.PageSize);

        PagedResult<UserDto> result = await sender.Send(query, ct);

        ListUsersResponse response = new (
            result.Items.Select(mapper.Map<UserResponseDto>).ToList(),
            result.TotalCount,
            result.PageNumber,
            result.PageSize,
            result.TotalPages,
            result.HasPreviousPage,
            result.HasNextPage);

        await Send.OkAsync(response, ct);
    }
}

/// <summary>
/// Запрос для получения списка пользователей.
/// </summary>
internal sealed record ListUsersRequest
{
    /// <summary>
    /// Получает или задает идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Получает или задает номер страницы (начинается с 1).
    /// </summary>
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Получает или задает размер страницы.
    /// </summary>
    public int PageSize { get; init; } = 10;
}

/// <summary>
/// Ответ со списком пользователей.
/// </summary>
internal sealed record ListUsersResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListUsersResponse"/>.
    /// </summary>
    /// <param name="items">Список пользователей.</param>
    /// <param name="totalCount">Общее количество пользователей.</param>
    /// <param name="pageNumber">Номер текущей страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="totalPages">Общее количество страниц.</param>
    /// <param name="hasPreviousPage">Значение, указывающее, есть ли предыдущая страница.</param>
    /// <param name="hasNextPage">Значение, указывающее, есть ли следующая страница.</param>
    public ListUsersResponse(
        IReadOnlyList<UserResponseDto> items,
        int totalCount,
        int pageNumber,
        int pageSize,
        int totalPages,
        bool hasPreviousPage,
        bool hasNextPage)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = totalPages;
        HasPreviousPage = hasPreviousPage;
        HasNextPage = hasNextPage;
    }

    /// <summary>
    /// Получает список пользователей.
    /// </summary>
    public IReadOnlyList<UserResponseDto> Items { get; }

    /// <summary>
    /// Получает общее количество пользователей.
    /// </summary>
    public int TotalCount { get; }

    /// <summary>
    /// Получает номер текущей страницы.
    /// </summary>
    public int PageNumber { get; }

    /// <summary>
    /// Получает размер страницы.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Получает общее количество страниц.
    /// </summary>
    public int TotalPages { get; }

    /// <summary>
    /// Получает значение, указывающее, есть ли предыдущая страница.
    /// </summary>
    public bool HasPreviousPage { get; }

    /// <summary>
    /// Получает значение, указывающее, есть ли следующая страница.
    /// </summary>
    public bool HasNextPage { get; }
}
