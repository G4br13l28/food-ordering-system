using MediatR;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

public record UpdateDriverAvailabilityCommand(
    DeliveryDriverId DeliveryDriverId,
    DriverStatus Status
) : IRequest<bool>;