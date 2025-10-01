using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Orders.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Orders.Handlers.Commands;

public class AssignDeliveryDriverHandler : IRequestHandler<AssignDeliveryDriverCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public AssignDeliveryDriverHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignDeliveryDriverCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            throw new NotFoundException($"Order with ID {request.OrderId.Value} not found");

        var driver = await _context.DeliveryDrivers
            .FirstOrDefaultAsync(d => d.Id == request.DeliveryDriverId, cancellationToken);

        if (driver == null)
            throw new NotFoundException($"DeliveryDriver with ID {request.DeliveryDriverId.Value} not found");

        order.AssignDeliveryDriver(request.DeliveryDriverId);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}