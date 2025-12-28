namespace Identity.Application.Features.Roles.Commands.UpdateRole.Validators;

using FluentValidation;
using UpdateRole;

/// <summary>
/// Валидатор для команды обновления роли.
/// </summary>
public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UpdateRoleCommandValidator"/>.
    /// </summary>
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Идентификатор роли обязателен для заполнения.");

        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Название роли не должно превышать 100 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Описание роли не должно превышать 500 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
