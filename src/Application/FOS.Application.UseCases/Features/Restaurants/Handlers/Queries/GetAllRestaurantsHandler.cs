using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.RestaurantAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Queries;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Queries;

public class GetAllRestaurantsHandler : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<Restaurant>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetAllRestaurantsHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Restaurant>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}