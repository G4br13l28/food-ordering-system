using MediatR;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Restaurants.Commands;

public record DeleteRestaurantCommand(
    RestaurantId RestaurantId
) : IRequest<bool>;