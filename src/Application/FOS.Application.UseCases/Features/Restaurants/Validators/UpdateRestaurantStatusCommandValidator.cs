using FluentValidation;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Validators;

public class UpdateRestaurantStatusCommandValidator : AbstractValidator<UpdateRestaurantStatusCommand>
{
    public UpdateRestaurantStatusCommandValidator()
    {
        RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("Restaurant ID is required");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid restaurant status");
    }
}
