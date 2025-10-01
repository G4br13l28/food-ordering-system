using FluentValidation;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Validators;

public class CreateDeliveryDriverCommandValidator : AbstractValidator<CreateDeliveryDriverCommand>
{
    public CreateDeliveryDriverCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(50).WithMessage("First name must not exceed 50 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(50).WithMessage("Last name must not exceed 50 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("Invalid phone number format")
            .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters");

        RuleFor(x => x.LicenseNumber)
            .NotEmpty().WithMessage("License number is required")
            .MaximumLength(50).WithMessage("License number must not exceed 50 characters");

        RuleFor(x => x.VehicleType)
            .NotEmpty().WithMessage("Vehicle type is required")
            .MaximumLength(50).WithMessage("Vehicle type must not exceed 50 characters");

        RuleFor(x => x.VehiclePlate)
            .NotEmpty().WithMessage("Vehicle plate is required")
            .MaximumLength(20).WithMessage("Vehicle plate must not exceed 20 characters");
    }
}
