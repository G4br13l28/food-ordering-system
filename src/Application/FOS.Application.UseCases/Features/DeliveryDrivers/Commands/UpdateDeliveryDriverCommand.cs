using MediatR;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

public record UpdateDeliveryDriverCommand(
    DeliveryDriverId DeliveryDriverId,
    string? FirstName = null,
    string? LastName = null,
    string? Email = null,
    string? PhoneNumber = null,
    string? LicenseNumber = null,
    string? VehicleType = null,
    string? VehiclePlate = null
) : IRequest<bool>;