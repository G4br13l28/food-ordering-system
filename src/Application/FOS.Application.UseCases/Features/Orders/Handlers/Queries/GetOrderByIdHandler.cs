using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.OrderAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Queries;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Queries;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Order?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetOrderByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
    }
}