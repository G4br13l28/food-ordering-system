using FluentValidation;
using FOS.Application.UseCases.Features.Orders.Commands;

namespace FOS.Application.UseCases.Features.Orders.Validators;

public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotNull().WithMessage("Order ID is required");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid order status");
    }
}
