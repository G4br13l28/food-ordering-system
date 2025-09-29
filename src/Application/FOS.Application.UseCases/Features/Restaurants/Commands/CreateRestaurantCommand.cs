using MediatR;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Restaurants.Commands;

public record CreateRestaurantCommand(
    string Name,
    string Description,
    string Email,
    string PhoneNumber,
    RestaurantAddress Address,
    string CuisineType,
    TimeSpan OpeningTime,
    TimeSpan ClosingTime
) : IRequest<RestaurantId>;

public record RestaurantAddress(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);