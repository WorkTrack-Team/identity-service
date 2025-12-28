namespace Identity.Domain.ValueObjects;

using System.Text.RegularExpressions;
using Ardalis.GuardClauses;

/// <summary>
/// Value Object для Slug с валидацией и правилами формирования.
/// </summary>
public sealed record Slug
{
    private static readonly Regex _slugRegex = new (
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(250));

    private const int _maxLength = 100;
    private const int _minLength = 3;

    /// <summary>
    /// Значение slug.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Создает новый Slug value object.
    /// </summary>
    /// <param name="value">Slug значение.</param>
    /// <exception cref="ArgumentException">Если slug невалидный.</exception>
    public Slug(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

#pragma warning disable CA1308 // Normalize strings to uppercase - slugs should be lowercase
        value = value.Trim().ToLowerInvariant();
#pragma warning restore CA1308

        if (value.Length < _minLength || value.Length > _maxLength)
        {
            throw new ArgumentException(
                $"Slug must be between {_minLength} and {_maxLength} characters. Actual length: {value.Length}",
                nameof(value));
        }

        if (!IsValid(value))
        {
            throw new ArgumentException(
                $"Invalid slug format: {value}. Slug must contain only lowercase letters, numbers, and hyphens.",
                nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Создает slug из строки (нормализует и валидирует).
    /// </summary>
    /// <param name="input">Входная строка.</param>
    /// <returns>Новый Slug.</returns>
    public static Slug FromString(string input)
    {
        Guard.Against.NullOrWhiteSpace(input);

        // Нормализация: убираем пробелы, приводим к lowercase, заменяем пробелы на дефисы
#pragma warning disable CA1308 // Normalize strings to uppercase - slugs should be lowercase
        string normalized = input
            .Trim()
            .ToLowerInvariant()
            .Replace(' ', '-');
#pragma warning restore CA1308

        // Удаляем все недопустимые символы
        normalized = Regex.Replace(
            normalized,
            @"[^a-z0-9-]",
            string.Empty,
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(250));

        // Удаляем множественные дефисы
        normalized = Regex.Replace(
            normalized,
            @"-+",
            "-",
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(250));

        // Удаляем дефисы в начале и конце
        normalized = normalized.Trim('-');

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException($"Cannot create slug from: {input}", nameof(input));
        }

        return new Slug(normalized);
    }

    /// <summary>
    /// Проверяет валидность slug.
    /// </summary>
    /// <param name="slug">Slug для проверки.</param>
    /// <returns>True, если slug валидный.</returns>
    public static bool IsValid(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return false;
        }

        if (slug.Length < _minLength || slug.Length > _maxLength)
        {
            return false;
        }

        try
        {
            return _slugRegex.IsMatch(slug);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Неявное преобразование в string.
    /// </summary>
    /// <param name="slug">Slug для преобразования.</param>
    /// <returns>Значение slug.</returns>
    public static implicit operator string(Slug? slug) => slug?.Value ?? string.Empty;

    /// <summary>
    /// Явное преобразование из string.
    /// </summary>
    /// <param name="value">Строковое значение для преобразования.</param>
    /// <returns>Новый Slug.</returns>
    public static explicit operator Slug(string value) => new (value);

    /// <summary>
    /// Возвращает строковое представление.
    /// </summary>
    /// <returns>Значение slug.</returns>
    public override string ToString() => Value;
}
