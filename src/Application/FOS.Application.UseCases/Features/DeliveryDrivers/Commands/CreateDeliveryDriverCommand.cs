using MediatR;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

public record CreateDeliveryDriverCommand(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string LicenseNumber,
    string VehicleType,
    string VehiclePlate
) : IRequest<DeliveryDriverId>;