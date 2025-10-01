using FluentValidation;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Validators;

public class RemoveMenuItemCommandValidator : AbstractValidator<RemoveMenuItemCommand>
{
    public RemoveMenuItemCommandValidator()
    {
        RuleFor(x => x.MenuId)
            .NotNull().WithMessage("Menu ID is required");

        RuleFor(x => x.MenuItemId)
            .NotNull().WithMessage("Menu item ID is required");
    }
}
