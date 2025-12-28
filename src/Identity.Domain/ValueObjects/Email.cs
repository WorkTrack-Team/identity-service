namespace Identity.Domain.ValueObjects;

using System.Text.RegularExpressions;
using Ardalis.GuardClauses;

/// <summary>
/// Value Object для Email адреса с валидацией.
/// </summary>
public sealed record Email
{
    private static readonly Regex _emailRegex = new (
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

    /// <summary>
    /// Значение email адреса.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Создает новый Email value object.
    /// </summary>
    /// <param name="value">Email адрес.</param>
    /// <exception cref="ArgumentException">Если email невалидный.</exception>
    public Email(string value)
    {
        Guard.Against.NullOrWhiteSpace(value);

#pragma warning disable CA1308 // Normalize strings to uppercase - email addresses should be lowercase
        value = value.Trim().ToLowerInvariant();
#pragma warning restore CA1308

        if (!IsValid(value))
        {
            throw new ArgumentException($"Invalid email format: {value}", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Проверяет валидность email адреса.
    /// </summary>
    /// <param name="email">Email адрес для проверки.</param>
    /// <returns>True, если email валидный.</returns>
    public static bool IsValid(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        try
        {
            return _emailRegex.IsMatch(email.Trim());
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Неявное преобразование в string.
    /// </summary>
    /// <param name="email">Email для преобразования.</param>
    /// <returns>Значение email.</returns>
    public static implicit operator string(Email? email) => email?.Value ?? string.Empty;

    /// <summary>
    /// Явное преобразование из string.
    /// </summary>
    /// <param name="value">Строковое значение для преобразования.</param>
    /// <returns>Новый Email.</returns>
    public static explicit operator Email(string value) => new (value);

    /// <summary>
    /// Создает Email из строки.
    /// </summary>
    /// <param name="value">Строковое значение.</param>
    /// <returns>Новый Email.</returns>
    public static Email FromString(string value) => new (value);

    /// <summary>
    /// Возвращает строковое представление.
    /// </summary>
    /// <returns>Значение email.</returns>
    public override string ToString() => Value;
}
