using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record CreateOrderCommand(
    CustomerId CustomerId,
    RestaurantId RestaurantId,
    List<OrderItemRequest> Items,
    string DeliveryAddress
) : IRequest<OrderId>;

public record OrderItemRequest(
    MenuItemId MenuItemId,
    int Quantity,
    decimal Price,
    string? SpecialInstructions = null
);