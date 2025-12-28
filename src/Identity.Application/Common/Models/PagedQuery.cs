namespace Identity.Application.Common.Models;

/// <summary>
/// Базовый класс для запросов с пагинацией.
/// </summary>
public abstract class PagedQuery
{
    /// <summary>
    /// Получает или задает номер страницы (начинается с 1).
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Получает или задает размер страницы.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Получает смещение для пагинации.
    /// </summary>
    public int Skip => (PageNumber - 1) * PageSize;

    /// <summary>
    /// Получает количество элементов для взятия.
    /// </summary>
    public int Take => PageSize;
}
