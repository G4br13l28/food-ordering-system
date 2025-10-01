using FluentValidation;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Validators;

public class DeleteRestaurantCommandValidator : AbstractValidator<DeleteRestaurantCommand>
{
    public DeleteRestaurantCommandValidator()
    {
        RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("Restaurant ID is required");
    }
}
