namespace Identity.Application.Features.Roles.Commands.AddPermission.Validators;

using FluentValidation;
using AddPermission;

/// <summary>
/// Валидатор для команды добавления разрешения роли.
/// </summary>
public sealed class AddPermissionToRoleCommandValidator : AbstractValidator<AddPermissionToRoleCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="AddPermissionToRoleCommandValidator"/>.
    /// </summary>
    public AddPermissionToRoleCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Идентификатор роли обязателен для заполнения.");

        RuleFor(x => x.PermissionId)
            .NotEmpty()
            .WithMessage("Идентификатор разрешения обязателен для заполнения.");
    }
}
