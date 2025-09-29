using MediatR;
using FOS.Domain.OrderAggregate;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Queries;

public record GetOrderByIdQuery(
    OrderId OrderId
) : IRequest<Order?>;