using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;
using MediatR;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Commands;

public class DeleteDeliveryDriverHandler: IRequestHandler<DeleteDeliveryDriverCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public DeleteDeliveryDriverHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteDeliveryDriverCommand request, CancellationToken cancellationToken)
    {
        var deliveryDriver = await _context.DeliveryDrivers.
            FindAsync(new object[] { request.DeliveryDriverId }, cancellationToken);
        if (deliveryDriver is null)
            throw new NotFoundException($"Delivery with ID {request.DeliveryDriverId.Value} not found");

        _context.DeliveryDrivers.Remove(deliveryDriver);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
