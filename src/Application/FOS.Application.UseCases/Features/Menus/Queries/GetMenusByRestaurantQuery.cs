using MediatR;
using FOS.Domain.MenuAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Queries;

public record GetMenusByRestaurantQuery(
    RestaurantId RestaurantId
) : IRequest<IEnumerable<Menu>>;