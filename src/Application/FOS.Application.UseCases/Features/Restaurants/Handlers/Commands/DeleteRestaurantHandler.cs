using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IFoodOrderingDbContext _context;

    public DeleteRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);

        if (restaurant == null)
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId.Value} not found");

        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync(cancellationToken);
    }
}