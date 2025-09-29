using MediatR;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Restaurants.Commands;

public record UpdateRestaurantCommand(
    RestaurantId RestaurantId,
    string? Name = null,
    string? Description = null,
    string? Email = null,
    string? PhoneNumber = null,
    RestaurantAddress? Address = null,
    string? CuisineType = null,
    TimeSpan? OpeningTime = null,
    TimeSpan? ClosingTime = null
) : IRequest<bool>;