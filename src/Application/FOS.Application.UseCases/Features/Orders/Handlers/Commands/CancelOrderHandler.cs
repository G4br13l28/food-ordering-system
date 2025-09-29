using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Commands;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Commands;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IFoodOrderingDbContext _context;

    public CancelOrderHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            throw new NotFoundException($"Order with ID {request.OrderId.Value} not found");

        order.Cancel(request.CancellationReason);

        await _context.SaveChangesAsync(cancellationToken);
    }
}