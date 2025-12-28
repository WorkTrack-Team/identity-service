namespace Identity.Application.Features.Permissions.Commands.CreatePermission.Validators;

using FluentValidation;
using CreatePermission;

/// <summary>
/// Валидатор для команды создания разрешения.
/// </summary>
public sealed class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="CreatePermissionCommandValidator"/>.
    /// </summary>
    public CreatePermissionCommandValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty()
            .WithMessage("Идентификатор арендатора обязателен для заполнения.");

        RuleFor(x => x.Resource)
            .NotEmpty()
            .WithMessage("Ресурс обязателен для заполнения.")
            .MaximumLength(100)
            .WithMessage("Ресурс не должен превышать 100 символов.");

        RuleFor(x => x.Action)
            .NotEmpty()
            .WithMessage("Действие обязательно для заполнения.")
            .MaximumLength(50)
            .WithMessage("Действие не должно превышать 50 символов.");

        RuleFor(x => x.Field)
            .MaximumLength(100)
            .WithMessage("Поле не должно превышать 100 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Field));

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Описание разрешения не должно превышать 500 символов.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
