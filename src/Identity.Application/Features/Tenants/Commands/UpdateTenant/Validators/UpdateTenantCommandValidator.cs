namespace Identity.Application.Features.Tenants.Commands.UpdateTenant.Validators;

using FluentValidation;
using UpdateTenant;

/// <summary>
/// Валидатор для команды обновления арендатора.
/// </summary>
public sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="UpdateTenantCommandValidator"/>.
    /// </summary>
    public UpdateTenantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.Name)
            .MaximumLength(200)
            .WithMessage("Название арендатора не должно превышать 200 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Name));
    }
}
