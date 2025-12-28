namespace Identity.Application.Features.Users.Commands.UpdateUser.Validators;

using FluentValidation;
using UpdateUser;

/// <summary>
/// Валидатор для команды обновления пользователя.
/// </summary>
public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UpdateUserCommandValidator"/>.
    /// </summary>
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Идентификатор пользователя обязателен для заполнения.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Некорректный формат email адреса.")
            .MaximumLength(256)
            .WithMessage("Email адрес не должен превышать 256 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.FirstName)
            .MaximumLength(100)
            .WithMessage("Имя пользователя не должно превышать 100 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(100)
            .WithMessage("Фамилия пользователя не должна превышать 100 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.LastName));
    }
}
