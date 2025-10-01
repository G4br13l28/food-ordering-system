using FluentValidation;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Validators;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantCommandValidator()
    {
        RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("Restaurant ID is required");

        When(x => !string.IsNullOrEmpty(x.Name), () =>
        {
            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Restaurant name must not exceed 100 characters");
        });

        When(x => !string.IsNullOrEmpty(x.Description), () =>
        {
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
        });

        When(x => !string.IsNullOrEmpty(x.Email), () =>
        {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters");
        });

        When(x => !string.IsNullOrEmpty(x.PhoneNumber), () =>
        {
            RuleFor(x => x.PhoneNumber)
                .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("Invalid phone number format")
                .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters");
        });

        When(x => x.Address != null, () =>
        {
            RuleFor(x => x.Address)
                .SetValidator(new RestaurantAddressValidator()!);
        });

        When(x => !string.IsNullOrEmpty(x.CuisineType), () =>
        {
            RuleFor(x => x.CuisineType)
                .MaximumLength(50).WithMessage("Cuisine type must not exceed 50 characters");
        });

        When(x => x.OpeningTime.HasValue && x.ClosingTime.HasValue, () =>
        {
            RuleFor(x => x.OpeningTime)
                .LessThan(x => x.ClosingTime).WithMessage("Opening time must be before closing time");
        });
    }
}
