using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.OrderAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Queries;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Queries;

public class GetOrdersByRestaurantHandler : IRequestHandler<GetOrdersByRestaurantQuery, List<Order>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetOrdersByRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> Handle(GetOrdersByRestaurantQuery request, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .AsNoTracking()
            .Where(o => o.RestaurantId == request.RestaurantId)
            .ToListAsync(cancellationToken);
    }
}