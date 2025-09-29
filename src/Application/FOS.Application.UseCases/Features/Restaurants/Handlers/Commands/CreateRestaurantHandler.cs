using MediatR;
using AutoMapper;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Restaurants.Commands;

namespace FOS.Application.UseCases.Features.Restaurants.Handlers.Commands;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, RestaurantId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public CreateRestaurantHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<RestaurantId> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = _mapper.Map<Restaurant>(request);

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync(cancellationToken);

        return restaurant.Id;
    }
}