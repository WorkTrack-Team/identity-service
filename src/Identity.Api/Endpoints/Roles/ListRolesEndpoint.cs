namespace Identity.Api.Endpoints.Roles;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.Common.Models;
using Application.DTOs;
using Identity.Application.Features.Roles.Queries.ListRoles;

/// <summary>
/// API endpoint для получения списка ролей.
/// </summary>
internal sealed class ListRolesEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<ListRolesRequest, ListRolesResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/roles");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает список ролей";
            s.Description = "Возвращает список ролей с пагинацией для указанного tenant";
            s.Responses[200] = "Список ролей успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListRolesRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ListRolesQuery(request.TenantId, request.PageNumber, request.PageSize);

        PagedResult<RoleDto> result = await sender.Send(query, ct);

        ListRolesResponse response = new (
            result.Items.Select(mapper.Map<RoleResponseDto>).ToList(),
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
/// Запрос для получения списка ролей.
/// </summary>
internal sealed record ListRolesRequest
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
/// Ответ со списком ролей.
/// </summary>
internal sealed record ListRolesResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListRolesResponse"/>.
    /// </summary>
    /// <param name="items">Список ролей.</param>
    /// <param name="totalCount">Общее количество ролей.</param>
    /// <param name="pageNumber">Номер текущей страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="totalPages">Общее количество страниц.</param>
    /// <param name="hasPreviousPage">Значение, указывающее, есть ли предыдущая страница.</param>
    /// <param name="hasNextPage">Значение, указывающее, есть ли следующая страница.</param>
    public ListRolesResponse(
        IReadOnlyList<RoleResponseDto> items,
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
    /// Получает список ролей.
    /// </summary>
    public IReadOnlyList<RoleResponseDto> Items { get; }

    /// <summary>
    /// Получает общее количество ролей.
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
