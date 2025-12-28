namespace Identity.Application.Features.Tenants.Commands.CreateTenant.Validators;

using FluentValidation;
using CreateTenant;

/// <summary>
/// Валидатор для команды создания арендатора.
/// </summary>
public sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreateTenantCommandValidator"/>.
    /// </summary>
    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название арендатора обязательно для заполнения.")
            .MaximumLength(200)
            .WithMessage("Название арендатора не должно превышать 200 символов.");

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Slug арендатора обязателен для заполнения.")
            .MaximumLength(100)
            .WithMessage("Slug арендатора не должен превышать 100 символов.")
            .Matches(@"^[a-z0-9-]+$")
            .WithMessage("Slug может содержать только строчные буквы, цифры и дефисы.");
    }
}
