using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.RestaurantAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Queries;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Queries;

public class GetRestaurantByIdHandler : IRequestHandler<GetRestaurantByIdQuery, Restaurant?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetRestaurantByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Restaurant?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);
    }
}