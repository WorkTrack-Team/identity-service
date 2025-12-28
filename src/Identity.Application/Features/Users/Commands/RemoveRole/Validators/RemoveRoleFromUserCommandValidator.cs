namespace Identity.Application.Features.Users.Commands.RemoveRole.Validators;

using FluentValidation;
using RemoveRole;

/// <summary>
/// Валидатор для команды удаления роли у пользователя.
/// </summary>
public sealed class RemoveRoleFromUserCommandValidator : AbstractValidator<RemoveRoleFromUserCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="RemoveRoleFromUserCommandValidator"/>.
    /// </summary>
    public RemoveRoleFromUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("Идентификатор пользователя обязателен для заполнения.");

        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Идентификатор роли обязателен для заполнения.");
    }
}
