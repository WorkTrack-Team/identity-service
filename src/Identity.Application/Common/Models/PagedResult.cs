namespace Identity.Application.Common.Models;

/// <summary>
/// Результат пагинации с данными.
/// </summary>
/// <typeparam name="T">Тип элементов в списке.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="PagedResult{T}"/>.
    /// </summary>
    /// <param name="items">Список элементов.</param>
    /// <param name="totalCount">Общее количество элементов.</param>
    /// <param name="pageNumber">Номер страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    public PagedResult(
        IReadOnlyList<T> items,
        int totalCount,
        int pageNumber,
        int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        HasPreviousPage = PageNumber > 1;
        HasNextPage = PageNumber < TotalPages;
    }

    /// <summary>
    /// Получает список элементов на текущей странице.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// Получает общее количество элементов.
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
