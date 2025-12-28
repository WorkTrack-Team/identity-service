namespace Identity.Api.Endpoints.Permissions;

using Ardalis.GuardClauses;
using FastEndpoints;
using MediatR;
using Application.Common.Models;
using Application.DTOs;
using Identity.Application.Features.Permissions.Queries.ListPermissions;

/// <summary>
/// Ответ с данными разрешения.
/// </summary>
internal sealed record PermissionResponseDto
{
    /// <summary>
    /// Идентификатор разрешения.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Идентификатор арендатора.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Ресурс разрешения.
    /// </summary>
    public string Resource { get; init; } = string.Empty;

    /// <summary>
    /// Действие разрешения.
    /// </summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>
    /// Поле для field-level ACL.
    /// </summary>
    public string? Field { get; init; }

    /// <summary>
    /// Описание разрешения.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Полное имя разрешения (Resource.Action или Resource.Field.Action).
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Дата создания.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>
    /// Идентификатор создателя.
    /// </summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>
    /// Идентификатор обновителя.
    /// </summary>
    public Guid? UpdatedBy { get; init; }
}

/// <summary>
/// API endpoint для получения списка разрешений.
/// </summary>
internal sealed class ListPermissionsEndpoint(ISender sender, MapsterMapper.IMapper mapper)
    : Endpoint<ListPermissionsRequest, ListPermissionsResponse>
{
    /// <inheritdoc />
    public override void Configure()
    {
        Get("/api/v1/permissions");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Получает список разрешений";
            s.Description = "Возвращает список разрешений с пагинацией для указанного tenant";
            s.Responses[200] = "Список разрешений успешно получен";
        });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(ListPermissionsRequest request, CancellationToken ct)
    {
        Guard.Against.Null(request);

        var query = new ListPermissionsQuery(request.TenantId, request.PageNumber, request.PageSize);

        PagedResult<PermissionDto> result = await sender.Send(query, ct);

        ListPermissionsResponse response = new (
            result.Items.Select(mapper.Map<PermissionResponseDto>).ToList(),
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
/// Запрос для получения списка разрешений.
/// </summary>
internal sealed record ListPermissionsRequest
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
/// Ответ со списком разрешений.
/// </summary>
internal sealed record ListPermissionsResponse
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="ListPermissionsResponse"/>.
    /// </summary>
    /// <param name="items">Список разрешений.</param>
    /// <param name="totalCount">Общее количество разрешений.</param>
    /// <param name="pageNumber">Номер текущей страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="totalPages">Общее количество страниц.</param>
    /// <param name="hasPreviousPage">Значение, указывающее, есть ли предыдущая страница.</param>
    /// <param name="hasNextPage">Значение, указывающее, есть ли следующая страница.</param>
    public ListPermissionsResponse(
        IReadOnlyList<PermissionResponseDto> items,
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
    /// Получает список разрешений.
    /// </summary>
    public IReadOnlyList<PermissionResponseDto> Items { get; }

    /// <summary>
    /// Получает общее количество разрешений.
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
