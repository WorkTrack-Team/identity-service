namespace Identity.Application.Features.Roles.Commands.CreateRole.Validators;

using FluentValidation;
using CreateRole;

/// <summary>
/// Валидатор для команды создания роли.
/// </summary>
public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreateRoleCommandValidator"/>.
    /// </summary>
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название роли обязательно для заполнения.")
            .MaximumLength(100)
            .WithMessage("Название роли не должно превышать 100 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Описание роли не должно превышать 500 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
