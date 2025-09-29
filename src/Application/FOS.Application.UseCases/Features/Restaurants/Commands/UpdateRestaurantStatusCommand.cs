using MediatR;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.Enums;

namespace FOS.Application.UseCases.Features.Restaurants.Commands;

public record UpdateRestaurantStatusCommand(
    RestaurantId RestaurantId,
    RestaurantStatus Status
) : IRequest<bool>;