using MediatR;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.RestaurantAggregate.Enums;

namespace FOS.Application.UseCases.Features.Restaurants.Queries;

public record GetAllRestaurantsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? CuisineType = null,
    RestaurantStatus? Status = null
) : IRequest<IEnumerable<Restaurant>>;