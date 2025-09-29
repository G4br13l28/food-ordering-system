using MediatR;
using FOS.Domain.OrderAggregate;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Orders.Queries;

public record GetOrdersByCustomerQuery(
    CustomerId CustomerId,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<Order>>;