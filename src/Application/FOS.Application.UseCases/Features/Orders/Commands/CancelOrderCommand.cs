using MediatR;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Commands;

public record CancelOrderCommand(
    OrderId OrderId,
    string Reason
) : IRequest<bool>;