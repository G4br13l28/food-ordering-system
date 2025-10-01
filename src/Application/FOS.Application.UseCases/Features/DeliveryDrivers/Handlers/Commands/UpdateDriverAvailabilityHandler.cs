using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Commands;

public class UpdateDriverAvailabilityHandler: IRequestHandler<UpdateDriverAvailabilityCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;
    public UpdateDriverAvailabilityHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateDriverAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var deliveryDriver = await _context.DeliveryDrivers.
            FindAsync(new object[] { request.DeliveryDriverId }, cancellationToken);
        if (deliveryDriver is null)
            throw new NotFoundException($"Delivery with ID {request.DeliveryDriverId.Value} not found");
        deliveryDriver.UpdateStatus(request.Status);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
