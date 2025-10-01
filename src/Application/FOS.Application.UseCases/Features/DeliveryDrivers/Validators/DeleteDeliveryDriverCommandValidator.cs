using FluentValidation;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Validators;

public class DeleteDeliveryDriverCommandValidator : AbstractValidator<DeleteDeliveryDriverCommand>
{
    public DeleteDeliveryDriverCommandValidator()
    {
        RuleFor(x => x.DeliveryDriverId)
            .NotNull().WithMessage("Delivery driver ID is required");
    }
}
