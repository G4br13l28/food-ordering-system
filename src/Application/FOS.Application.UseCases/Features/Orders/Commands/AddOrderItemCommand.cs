using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record AddOrderItemCommand(
    OrderId OrderId,
    MenuItemId MenuItemId,
    string ItemName,
    decimal UnitPrice,
    int Quantity,
    string? SpecialInstructions = null
) : IRequest<bool>;
