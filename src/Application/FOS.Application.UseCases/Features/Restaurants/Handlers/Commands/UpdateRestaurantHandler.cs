using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Restaurants.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken);

        if (restaurant == null)
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId.Value} not found");

        restaurant.UpdateBasicInfo(
            request.Name,
            request.Description,
            request.Email,
            request.PhoneNumber,
            request.CuisineType,
            request.OpeningTime,
            request.ClosingTime);

        if (request.Address != null)
        {
            restaurant.UpdateAddress(
                request.Address.Street,
                request.Address.City,
                request.Address.State,
                request.Address.ZipCode,
                request.Address.Country);
        }

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
