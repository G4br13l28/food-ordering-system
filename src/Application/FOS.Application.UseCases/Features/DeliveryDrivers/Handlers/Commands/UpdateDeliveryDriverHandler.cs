using AutoMapper;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;
using MediatR;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Commands;

public class UpdateDeliveryDriverHandler: IRequestHandler<UpdateDeliveryDriverCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateDeliveryDriverHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateDeliveryDriverCommand request, CancellationToken cancellationToken)
    {
        var deliveryDriver = await _context.DeliveryDrivers.
            FindAsync(new object[] { request.DeliveryDriverId }, cancellationToken);
        if (deliveryDriver is null)
            throw new NotFoundException($"Delivery with ID {request.DeliveryDriverId.Value} not found");
        
        // Update only the fields that are not null in the request
        deliveryDriver.UpdateBasicInfo(
            request.FirstName ?? deliveryDriver.FirstName,
            request.LastName ?? deliveryDriver.LastName,
            request.Email ?? deliveryDriver.Email,
            request.PhoneNumber ?? deliveryDriver.PhoneNumber,
            request.LicenseNumber ?? deliveryDriver.LicenseNumber,
            request.VehicleType ?? deliveryDriver.VehicleType,
            request.VehiclePlate ?? deliveryDriver.VehiclePlate
            );

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }   

}
