namespace Identity.Application.Common.Metrics;

/// <summary>
/// Smart enum для типов сущностей в метриках.
/// </summary>
public sealed record EntityType
{
    /// <summary>
    /// Сущность User.
    /// </summary>
    public static readonly EntityType User = new ("User");

    /// <summary>
    /// Сущность Tenant.
    /// </summary>
    public static readonly EntityType Tenant = new ("Tenant");

    /// <summary>
    /// Сущность Role.
    /// </summary>
    public static readonly EntityType Role = new ("Role");

    /// <summary>
    /// Сущность Permission.
    /// </summary>
    public static readonly EntityType Permission = new ("Permission");

    /// <summary>
    /// Неизвестная сущность.
    /// </summary>
    public static readonly EntityType Unknown = new ("Unknown");

    /// <summary>
    /// Значение типа сущности.
    /// </summary>
    public string Value { get; }

    private EntityType(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Определяет тип сущности из имени запроса.
    /// </summary>
    /// <param name="requestName">Имя запроса (например, "CreateUserCommand").</param>
    /// <returns>Тип сущности.</returns>
    public static EntityType FromRequestName(string requestName)
    {
        if (string.IsNullOrWhiteSpace(requestName))
        {
            return Unknown;
        }

        if (requestName.Contains("User", StringComparison.OrdinalIgnoreCase))
        {
            return User;
        }

        if (requestName.Contains("Tenant", StringComparison.OrdinalIgnoreCase))
        {
            return Tenant;
        }

        if (requestName.Contains("Role", StringComparison.OrdinalIgnoreCase))
        {
            return Role;
        }

        if (requestName.Contains("Permission", StringComparison.OrdinalIgnoreCase))
        {
            return Permission;
        }

        return Unknown;
    }

    /// <summary>
    /// Неявное преобразование в string.
    /// </summary>
    /// <param name="entityType">Тип сущности.</param>
    /// <returns>Значение типа сущности.</returns>
    public static implicit operator string(EntityType entityType) => entityType.Value;

    /// <summary>
    /// Возвращает строковое представление.
    /// </summary>
    /// <returns>Значение типа сущности.</returns>
    public override string ToString() => Value;
}
