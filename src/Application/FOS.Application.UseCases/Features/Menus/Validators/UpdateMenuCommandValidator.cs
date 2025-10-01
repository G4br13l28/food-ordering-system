using FluentValidation;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Validators;

public class UpdateMenuCommandValidator : AbstractValidator<UpdateMenuCommand>
{
    public UpdateMenuCommandValidator()
    {
        RuleFor(x => x.MenuId)
            .NotNull().WithMessage("Menu ID is required");

        When(x => !string.IsNullOrEmpty(x.Name), () =>
        {
            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Menu name must not exceed 100 characters");
        });

        When(x => !string.IsNullOrEmpty(x.Description), () =>
        {
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
        });
    }
}
