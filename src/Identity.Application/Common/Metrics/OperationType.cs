namespace Identity.Application.Common.Metrics;

/// <summary>
/// Smart enum для типов операций в метриках.
/// </summary>
public sealed record OperationType
{
    /// <summary>
    /// Операция создания.
    /// </summary>
    public static readonly OperationType Create = new ("create");

    /// <summary>
    /// Операция обновления.
    /// </summary>
    public static readonly OperationType Update = new ("update");

    /// <summary>
    /// Операция удаления.
    /// </summary>
    public static readonly OperationType Delete = new ("delete");

    /// <summary>
    /// Операция получения.
    /// </summary>
    public static readonly OperationType Get = new ("get");

    /// <summary>
    /// Операция назначения роли.
    /// </summary>
    public static readonly OperationType AssignRole = new ("assign_role");

    /// <summary>
    /// Операция удаления роли.
    /// </summary>
    public static readonly OperationType RemoveRole = new ("remove_role");

    /// <summary>
    /// Операция добавления разрешения.
    /// </summary>
    public static readonly OperationType AddPermission = new ("add_permission");

    /// <summary>
    /// Операция удаления разрешения.
    /// </summary>
    public static readonly OperationType RemovePermission = new ("remove_permission");

    /// <summary>
    /// Операция получения разрешений.
    /// </summary>
    public static readonly OperationType GetPermissions = new ("get_permissions");

    /// <summary>
    /// Неизвестная операция.
    /// </summary>
    public static readonly OperationType Unknown = new ("unknown");

    /// <summary>
    /// Значение типа операции.
    /// </summary>
    public string Value { get; }

    private OperationType(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Определяет тип операции из имени запроса.
    /// </summary>
    /// <param name="requestName">Имя запроса (например, "CreateUserCommand").</param>
    /// <returns>Тип операции.</returns>
    public static OperationType FromRequestName(string requestName)
    {
        if (string.IsNullOrWhiteSpace(requestName))
        {
            return Unknown;
        }

        if (requestName.Contains("Create", StringComparison.OrdinalIgnoreCase))
        {
            return Create;
        }

        if (requestName.Contains("Update", StringComparison.OrdinalIgnoreCase))
        {
            return Update;
        }

        if (requestName.Contains("Delete", StringComparison.OrdinalIgnoreCase))
        {
            return Delete;
        }

        if (requestName.Contains("Get", StringComparison.OrdinalIgnoreCase))
        {
            return Get;
        }

        if (requestName.Contains("Assign", StringComparison.OrdinalIgnoreCase))
        {
            return AssignRole;
        }

        if (requestName.Contains("Remove", StringComparison.OrdinalIgnoreCase))
        {
            return RemoveRole;
        }

        if (requestName.Contains("Add", StringComparison.OrdinalIgnoreCase))
        {
            return AddPermission;
        }

        return Unknown;
    }

    /// <summary>
    /// Неявное преобразование в string.
    /// </summary>
    /// <param name="operationType">Тип операции.</param>
    /// <returns>Значение типа операции.</returns>
    public static implicit operator string(OperationType operationType) => operationType.Value;

    /// <summary>
    /// Возвращает строковое представление.
    /// </summary>
    /// <returns>Значение типа операции.</returns>
    public override string ToString() => Value;
}
