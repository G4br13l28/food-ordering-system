using FluentValidation;
using FOS.Application.UseCases.Features.Orders.Commands;

namespace FOS.Application.UseCases.Features.Orders.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotNull().WithMessage("Customer ID is required");

        RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("Restaurant ID is required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Order must contain at least one item")
            .Must(items => items != null && items.Count > 0).WithMessage("Order must contain at least one item");

        RuleForEach(x => x.Items)
            .SetValidator(new OrderItemRequestValidator());

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty().WithMessage("Delivery address is required")
            .MaximumLength(500).WithMessage("Delivery address must not exceed 500 characters");
    }
}

public class OrderItemRequestValidator : AbstractValidator<OrderItemRequest>
{
    public OrderItemRequestValidator()
    {
        RuleFor(x => x.MenuItemId)
            .NotNull().WithMessage("Menu item ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero");

        When(x => !string.IsNullOrEmpty(x.SpecialInstructions), () =>
        {
            RuleFor(x => x.SpecialInstructions)
                .MaximumLength(500).WithMessage("Special instructions must not exceed 500 characters");
        });
    }
}
