using MediatR;
using FOS.Domain.OrderAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;

namespace FOS.Application.UseCases.Features.Orders.Queries;

public record GetOrdersByRestaurantQuery(
    RestaurantId RestaurantId,
    OrderStatus? Status = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<Order>>;