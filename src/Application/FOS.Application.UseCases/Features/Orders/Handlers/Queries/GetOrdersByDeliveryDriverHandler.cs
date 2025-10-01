using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.OrderAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Queries;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Queries;

public class GetOrdersByDeliveryDriverHandler : IRequestHandler<GetOrdersByDeliveryDriverQuery, IEnumerable<Order>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetOrdersByDeliveryDriverHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> Handle(GetOrdersByDeliveryDriverQuery request, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .AsNoTracking()
            .Where(o => o.DeliveryDriverId == request.DeliveryDriverId)
            .ToListAsync(cancellationToken);
    }
}