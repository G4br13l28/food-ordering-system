using FluentValidation;
using FOS.Application.UseCases.Features.Orders.Commands;

namespace FOS.Application.UseCases.Features.Orders.Validators;

public class AssignDeliveryDriverCommandValidator : AbstractValidator<AssignDeliveryDriverCommand>
{
    public AssignDeliveryDriverCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotNull().WithMessage("Order ID is required");

        RuleFor(x => x.DeliveryDriverId)
            .NotNull().WithMessage("Delivery driver ID is required");
    }
}
