using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public DeleteRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);

        if (restaurant == null)
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId.Value} not found");

        _context.Restaurants.Remove(restaurant);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}