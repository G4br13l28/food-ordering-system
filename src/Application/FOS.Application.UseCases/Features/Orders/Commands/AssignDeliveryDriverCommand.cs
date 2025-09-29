using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record AssignDeliveryDriverCommand(
    OrderId OrderId,
    DeliveryDriverId DeliveryDriverId
) : IRequest<bool>;