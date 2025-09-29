using MediatR;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Restaurants.Queries;

public record GetRestaurantByIdQuery(
    RestaurantId RestaurantId
) : IRequest<Restaurant?>;