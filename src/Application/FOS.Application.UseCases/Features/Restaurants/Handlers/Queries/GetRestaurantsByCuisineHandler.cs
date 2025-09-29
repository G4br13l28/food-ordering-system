using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.RestaurantAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Queries;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Queries;

public class GetRestaurantsByCuisineHandler : IRequestHandler<GetRestaurantsByCuisineQuery, List<Restaurant>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetRestaurantsByCuisineHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Restaurant>> Handle(GetRestaurantsByCuisineQuery request, CancellationToken cancellationToken)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Where(r => r.CuisineType == request.CuisineType)
            .ToListAsync(cancellationToken);
    }
}