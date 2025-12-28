namespace Identity.Application.Features.Users.Commands.AssignRole.Validators;

using FluentValidation;
using AssignRole;

/// <summary>
/// Валидатор для команды назначения роли пользователю.
/// </summary>
public sealed class AssignRoleToUserCommandValidator : AbstractValidator<AssignRoleToUserCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="AssignRoleToUserCommandValidator"/>.
    /// </summary>
    public AssignRoleToUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("Идентификатор пользователя обязателен для заполнения.");

        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Идентификатор роли обязателен для заполнения.");
    }
}
