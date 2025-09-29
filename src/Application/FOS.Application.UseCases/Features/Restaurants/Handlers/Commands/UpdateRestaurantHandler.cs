using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand, RestaurantId>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<RestaurantId> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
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

        await _context.SaveChangesAsync(cancellationToken);

        return restaurant.Id;
    }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}