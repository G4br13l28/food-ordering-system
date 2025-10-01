using FluentValidation;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Validators;

public class UpdateDeliveryDriverCommandValidator : AbstractValidator<UpdateDeliveryDriverCommand>
{
    public UpdateDeliveryDriverCommandValidator()
    {
        RuleFor(x => x.DeliveryDriverId)
            .NotNull().WithMessage("Delivery driver ID is required");

        When(x => !string.IsNullOrEmpty(x.FirstName), () =>
        {
            RuleFor(x => x.FirstName)
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters");
        });

        When(x => !string.IsNullOrEmpty(x.LastName), () =>
        {
            RuleFor(x => x.LastName)
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters");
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

        When(x => !string.IsNullOrEmpty(x.LicenseNumber), () =>
        {
            RuleFor(x => x.LicenseNumber)
                .MaximumLength(50).WithMessage("License number must not exceed 50 characters");
        });

        When(x => !string.IsNullOrEmpty(x.VehicleType), () =>
        {
            RuleFor(x => x.VehicleType)
                .MaximumLength(50).WithMessage("Vehicle type must not exceed 50 characters");
        });

        When(x => !string.IsNullOrEmpty(x.VehiclePlate), () =>
        {
            RuleFor(x => x.VehiclePlate)
                .MaximumLength(20).WithMessage("Vehicle plate must not exceed 20 characters");
        });
    }
}
