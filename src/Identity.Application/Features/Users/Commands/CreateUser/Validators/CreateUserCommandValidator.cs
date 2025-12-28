namespace Identity.Application.Features.Users.Commands.CreateUser.Validators;

using FluentValidation;
using CreateUser;

/// <summary>
/// Валидатор для команды создания пользователя.
/// </summary>
public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreateUserCommandValidator"/>.
    /// </summary>
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email адрес обязателен для заполнения.")
            .EmailAddress()
            .WithMessage("Некорректный формат email адреса.")
            .MaximumLength(256)
            .WithMessage("Email адрес не должен превышать 256 символов.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Имя пользователя обязательно для заполнения.")
            .MaximumLength(100)
            .WithMessage("Имя пользователя не должно превышать 100 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Фамилия пользователя обязательна для заполнения.")
            .MaximumLength(100)
            .WithMessage("Фамилия пользователя не должна превышать 100 символов.");

        RuleFor(x => x.KeycloakUserId)
            .MaximumLength(100)
            .WithMessage("Идентификатор Keycloak не должен превышать 100 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.KeycloakUserId));
    }
}
