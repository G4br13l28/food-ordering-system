using FluentValidation;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Validators;

public class UpdateDriverAvailabilityCommandValidator : AbstractValidator<UpdateDriverAvailabilityCommand>
{
    public UpdateDriverAvailabilityCommandValidator()
    {
        RuleFor(x => x.DeliveryDriverId)
            .NotNull().WithMessage("Delivery driver ID is required");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid driver status");
    }
}
