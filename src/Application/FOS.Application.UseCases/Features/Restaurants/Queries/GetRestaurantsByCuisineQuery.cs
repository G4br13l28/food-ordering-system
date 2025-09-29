using MediatR;
using FOS.Domain.RestaurantAggregate;

namespace FOS.Application.UseCases.Features.Restaurants.Queries;

public record GetRestaurantsByCuisineQuery(
    string CuisineType,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<Restaurant>>;