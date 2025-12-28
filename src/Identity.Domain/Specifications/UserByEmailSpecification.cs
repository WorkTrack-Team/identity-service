namespace Identity.Domain.Specifications;

using Ardalis.Specification;
using Entities;

/// <summary>
/// Specification для поиска пользователя по email в рамках tenant.
/// </summary>
public sealed class UserByEmailSpecification : Specification<User>
{
    /// <summary>
    /// Создает новую спецификацию для поиска пользователя по email.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес пользователя.</param>
    public UserByEmailSpecification(Guid tenantId, string email)
    {
        Query
            .Where(u => u.TenantId == tenantId && u.Email == email)
            .AsNoTracking();
    }
}

/// <summary>
/// Specification для проверки существования пользователя с email в рамках tenant.
/// </summary>
public sealed class UserExistsByEmailSpecification : Specification<User>
{
    /// <summary>
    /// Создает новую спецификацию для проверки существования пользователя.
    /// </summary>
    /// <param name="tenantId">Идентификатор арендатора.</param>
    /// <param name="email">Email адрес пользователя.</param>
    public UserExistsByEmailSpecification(Guid tenantId, string email)
    {
        Query
            .Where(u => u.TenantId == tenantId && u.Email == email)
            .AsNoTracking();
    }
}
