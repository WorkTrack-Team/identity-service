namespace Identity.Application.Features.Roles.Commands.RemovePermission.Validators;

using FluentValidation;
using RemovePermission;

/// <summary>
/// Валидатор для команды удаления разрешения у роли.
/// </summary>
public sealed class RemovePermissionFromRoleCommandValidator : AbstractValidator<RemovePermissionFromRoleCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="RemovePermissionFromRoleCommandValidator"/>.
    /// </summary>
    public RemovePermissionFromRoleCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Идентификатор роли обязателен для заполнения.");

        RuleFor(x => x.PermissionId)
            .NotEmpty()
            .WithMessage("Идентификатор разрешения обязателен для заполнения.");
    }
}
