using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Application.UseCases.Features.Payments.Handlers.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Commands;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public CancelOrderHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            throw new NotFoundException($"Order with ID {request.OrderId.Value} not found");

        order.Cancel(request.Reason);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}