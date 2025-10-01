using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class UpdateRestaurantStatusHandler : IRequestHandler<UpdateRestaurantStatusCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateRestaurantStatusHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateRestaurantStatusCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);

        if (restaurant == null)
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId.Value} not found");

        restaurant.ChangeStatus(request.Status);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}