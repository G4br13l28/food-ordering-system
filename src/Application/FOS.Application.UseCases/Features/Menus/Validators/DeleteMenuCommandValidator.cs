using FluentValidation;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Validators;

public class DeleteMenuCommandValidator : AbstractValidator<DeleteMenuCommand>
{
    public DeleteMenuCommandValidator()
    {
        RuleFor(x => x.MenuId)
            .NotNull().WithMessage("Menu ID is required");
    }
}
