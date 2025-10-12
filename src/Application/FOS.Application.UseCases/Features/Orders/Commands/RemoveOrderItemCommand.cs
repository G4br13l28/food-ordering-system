using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record RemoveOrderItemCommand(
    OrderId OrderId,
    MenuItemId MenuItemId
) : IRequest<bool>;
