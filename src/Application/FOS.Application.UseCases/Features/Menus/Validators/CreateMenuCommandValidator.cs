using FluentValidation;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Validators;

public class CreateMenuCommandValidator : AbstractValidator<CreateMenuCommand>
{
    public CreateMenuCommandValidator()
    {
        RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("Restaurant ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Menu name is required")
            .MaximumLength(100).WithMessage("Menu name must not exceed 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }
}
