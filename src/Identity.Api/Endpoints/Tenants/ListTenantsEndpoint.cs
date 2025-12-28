namespace Identity.Api.Endpoints.Tenants;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.Common.Models;
using Application.DTOs;
using Identity.Application.Features.Tenants.Queries.ListTenants;

/// <summary>
/// API endpoint для получения списка арендаторов.
/// </summary>
internal sealed class ListTenantsEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<ListTenantsRequest, ListTenantsResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/tenants");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает список арендаторов";
            s.Description = "Возвращает список арендаторов с пагинацией";
            s.Responses[200] = "Список арендаторов успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListTenantsRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ListTenantsQuery(request.PageNumber, request.PageSize);

        PagedResult<TenantDto> result = await sender.Send(query, ct);

        ListTenantsResponse response = new (
            result.Items.Select(mapper.Map<TenantResponseDto>).ToList(),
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
/// Запрос для получения списка арендаторов.
/// </summary>
internal sealed record ListTenantsRequest
{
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
/// Ответ со списком арендаторов.
/// </summary>
internal sealed record ListTenantsResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListTenantsResponse"/>.
    /// </summary>
    /// <param name="items">Список арендаторов.</param>
    /// <param name="totalCount">Общее количество арендаторов.</param>
    /// <param name="pageNumber">Номер текущей страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="totalPages">Общее количество страниц.</param>
    /// <param name="hasPreviousPage">Значение, указывающее, есть ли предыдущая страница.</param>
    /// <param name="hasNextPage">Значение, указывающее, есть ли следующая страница.</param>
    public ListTenantsResponse(
        IReadOnlyList<TenantResponseDto> items,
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
    /// Получает список арендаторов.
    /// </summary>
    public IReadOnlyList<TenantResponseDto> Items { get; }

    /// <summary>
    /// Получает общее количество арендаторов.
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
