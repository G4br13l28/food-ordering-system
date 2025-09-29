using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record UpdateOrderStatusCommand(
    OrderId OrderId,
    OrderStatus Status
) : IRequest<bool>;