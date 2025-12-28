namespace Identity.Domain.ValueObjects;

using Ardalis.GuardClauses;

/// <summary>
/// Value Object для полного имени разрешения (Resource.Field.Action или Resource.Action).
/// </summary>
public sealed record PermissionName
{
    /// <summary>
    /// Ресурс разрешения.
    /// </summary>
    public string Resource { get; }

    /// <summary>
    /// Действие разрешения.
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// Поле для field-level ACL (необязательно).
    /// </summary>
    public string? Field { get; }

    /// <summary>
    /// Полное имя разрешения.
    /// </summary>
    public string FullName { get; }

    /// <summary>
    /// Создает новый PermissionName value object.
    /// </summary>
    /// <param name="resource">Ресурс разрешения.</param>
    /// <param name="action">Действие разрешения.</param>
    /// <param name="field">Поле для field-level ACL (необязательно).</param>
    /// <exception cref="ArgumentException">Если параметры невалидные.</exception>
    public PermissionName(string resource, string action, string? field = null)
    {
        Guard.Against.NullOrWhiteSpace(resource);
        Guard.Against.NullOrWhiteSpace(action);

        Resource = resource.Trim();
        Action = action.Trim();
        Field = string.IsNullOrWhiteSpace(field) ? null : field.Trim();

        FullName = string.IsNullOrWhiteSpace(Field)
            ? $"{Resource}.{Action}"
            : $"{Resource}.{Field}.{Action}";
    }

    /// <summary>
    /// Парсит полное имя разрешения в PermissionName.
    /// </summary>
    /// <param name="fullName">Полное имя разрешения (Resource.Action или Resource.Field.Action).</param>
    /// <returns>Новый PermissionName.</returns>
    /// <exception cref="ArgumentException">Если формат невалидный.</exception>
    public static PermissionName Parse(string fullName)
    {
        Guard.Against.NullOrWhiteSpace(fullName);

        string[] parts = fullName.Split('.', StringSplitOptions.RemoveEmptyEntries);

        return parts.Length switch
        {
            2 => new PermissionName(parts[0], parts[1]),
            3 => new PermissionName(parts[0], parts[2], parts[1]),
            _ => throw new ArgumentException(
                $"Invalid permission name format: {fullName}. Expected 'Resource.Action' or 'Resource.Field.Action'",
                nameof(fullName))
        };
    }

    /// <summary>
    /// Пытается распарсить полное имя разрешения.
    /// </summary>
    /// <param name="fullName">Полное имя разрешения.</param>
    /// <param name="permissionName">Результат парсинга.</param>
    /// <returns>True, если парсинг успешен.</returns>
    public static bool TryParse(string fullName, out PermissionName? permissionName)
    {
        permissionName = null;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return false;
        }

        try
        {
            permissionName = Parse(fullName);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>
    /// Неявное преобразование в string.
    /// </summary>
    /// <param name="permissionName">PermissionName для преобразования.</param>
    /// <returns>Полное имя разрешения.</returns>
    public static implicit operator string(PermissionName? permissionName) => permissionName?.FullName ?? string.Empty;

    /// <summary>
    /// Возвращает строковое представление.
    /// </summary>
    /// <returns>Полное имя разрешения.</returns>
    public override string ToString() => FullName;
}
