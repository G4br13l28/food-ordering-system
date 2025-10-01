using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.OrderAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Queries;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Queries;

public class GetOrdersByCustomerHandler : IRequestHandler<GetOrdersByCustomerQuery, IEnumerable<Order>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetOrdersByCustomerHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .AsNoTracking()
            .Where(o => o.CustomerId == request.CustomerId)
            .ToListAsync(cancellationToken);
    }
}