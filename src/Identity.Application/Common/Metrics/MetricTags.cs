namespace Identity.Application.Common.Metrics;

/// <summary>
/// Предопределенные объекты для метрик, чтобы избежать аллокаций при каждом вызове.
/// Используется для оптимизации производительности при записи метрик.
/// </summary>
public static class MetricTags
{
    // Operation tags

    /// <summary>
    /// Тег операции создания.
    /// </summary>
    public static readonly object CreateOperation = new { operation = "create" };

    /// <summary>
    /// Тег операции обновления.
    /// </summary>
    public static readonly object UpdateOperation = new { operation = "update" };

    /// <summary>
    /// Тег операции удаления.
    /// </summary>
    public static readonly object DeleteOperation = new { operation = "delete" };

    /// <summary>
    /// Тег операции получения.
    /// </summary>
    public static readonly object GetOperation = new { operation = "get" };

    /// <summary>
    /// Тег операции назначения роли.
    /// </summary>
    public static readonly object AssignRoleOperation = new { operation = "assign_role" };

    /// <summary>
    /// Тег операции удаления роли.
    /// </summary>
    public static readonly object RemoveRoleOperation = new { operation = "remove_role" };

    /// <summary>
    /// Тег операции добавления разрешения.
    /// </summary>
    public static readonly object AddPermissionOperation = new { operation = "add_permission" };

    /// <summary>
    /// Тег операции удаления разрешения.
    /// </summary>
    public static readonly object RemovePermissionOperation = new { operation = "remove_permission" };

    /// <summary>
    /// Тег операции получения разрешений.
    /// </summary>
    public static readonly object GetPermissionsOperation = new { operation = "get_permissions" };

    // Status tags

    /// <summary>
    /// Тег статуса успеха.
    /// </summary>
    public static readonly object SuccessStatus = new { status = "success" };

    /// <summary>
    /// Тег статуса ошибки.
    /// </summary>
    public static readonly object ErrorStatus = new { status = "error" };

    /// <summary>
    /// Тег статуса "не найдено".
    /// </summary>
    public static readonly object NotFoundStatus = new { status = "not_found" };

    // Entity tags

    /// <summary>
    /// Тег сущности User.
    /// </summary>
    public static readonly object UserEntity = new { entity = "User" };

    /// <summary>
    /// Тег сущности Tenant.
    /// </summary>
    public static readonly object TenantEntity = new { entity = "Tenant" };

    /// <summary>
    /// Тег сущности Role.
    /// </summary>
    public static readonly object RoleEntity = new { entity = "Role" };

    /// <summary>
    /// Тег сущности Permission.
    /// </summary>
    public static readonly object PermissionEntity = new { entity = "Permission" };

    // Error reason tags

    /// <summary>
    /// Тег причины ошибки: арендатор не найден.
    /// </summary>
    public static readonly object TenantNotFoundReason = new { reason = "tenant_not_found" };

    /// <summary>
    /// Тег причины ошибки: email уже существует.
    /// </summary>
    public static readonly object EmailExistsReason = new { reason = "email_exists" };

    /// <summary>
    /// Тег причины ошибки: slug уже существует.
    /// </summary>
    public static readonly object SlugExistsReason = new { reason = "slug_exists" };

    /// <summary>
    /// Тег причины ошибки: не найдено.
    /// </summary>
    public static readonly object NotFoundReason = new { reason = "not_found" };

    /// <summary>
    /// Тег причины ошибки: пользователь не найден.
    /// </summary>
    public static readonly object UserNotFoundReason = new { reason = "user_not_found" };

    /// <summary>
    /// Тег причины ошибки: роль не найдена.
    /// </summary>
    public static readonly object RoleNotFoundReason = new { reason = "role_not_found" };

    /// <summary>
    /// Тег причины ошибки: разрешение не найдено.
    /// </summary>
    public static readonly object PermissionNotFoundReason = new { reason = "permission_not_found" };

    /// <summary>
    /// Тег причины ошибки: разрешение уже существует.
    /// </summary>
    public static readonly object PermissionExistsReason = new { reason = "permission_exists" };

    /// <summary>
    /// Тег причины ошибки: несоответствие арендатора.
    /// </summary>
    public static readonly object TenantMismatchReason = new { reason = "tenant_mismatch" };

    /// <summary>
    /// Тег причины ошибки: имя уже существует.
    /// </summary>
    public static readonly object NameExistsReason = new { reason = "name_exists" };

    // Helper methods для комбинирования тегов

    /// <summary>
    /// Комбинирует два тега.
    /// </summary>
    /// <param name="tag1">Первый тег.</param>
    /// <param name="tag2">Второй тег.</param>
    /// <returns>Комбинированный тег.</returns>
    public static object Combine(object tag1, object tag2)
    {
        // Для простоты возвращаем анонимный объект, но в production можно использовать более эффективные структуры
        return new { tag1, tag2 };
    }

    /// <summary>
    /// Создает тег с операцией и статусом.
    /// </summary>
    /// <param name="operation">Операция.</param>
    /// <param name="status">Статус.</param>
    /// <returns>Тег с операцией и статусом.</returns>
    public static object WithStatus(object operation, string status)
    {
        return new { operation = GetOperationValue(operation), status };
    }

    /// <summary>
    /// Создает тег с операцией и причиной.
    /// </summary>
    /// <param name="operation">Операция.</param>
    /// <param name="reason">Причина.</param>
    /// <returns>Тег с операцией и причиной.</returns>
    public static object WithReason(object operation, string reason)
    {
        return new { operation = GetOperationValue(operation), reason };
    }

    /// <summary>
    /// Создает тег с операцией и сущностью.
    /// </summary>
    /// <param name="operation">Операция.</param>
    /// <param name="entity">Сущность.</param>
    /// <returns>Тег с операцией и сущностью.</returns>
    public static object WithEntity(object operation, string entity)
    {
        return new { operation = GetOperationValue(operation), entity };
    }

    /// <summary>
    /// Извлекает строковое значение операции из объекта тега.
    /// </summary>
    /// <param name="operation">Объект операции.</param>
    /// <returns>Строковое значение операции.</returns>
    private static string GetOperationValue(object operation)
    {
        // Простое извлечение значения operation из анонимного объекта
        // В production можно использовать reflection или более эффективные методы
        return operation switch
        {
            _ when operation == CreateOperation => "create",
            _ when operation == UpdateOperation => "update",
            _ when operation == DeleteOperation => "delete",
            _ when operation == GetOperation => "get",
            _ when operation == AssignRoleOperation => "assign_role",
            _ when operation == RemoveRoleOperation => "remove_role",
            _ when operation == AddPermissionOperation => "add_permission",
            _ when operation == RemovePermissionOperation => "remove_permission",
            _ when operation == GetPermissionsOperation => "get_permissions",
            _ => "unknown"
        };
    }
}
