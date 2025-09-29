using MediatR;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

public record DeleteDeliveryDriverCommand(
    DeliveryDriverId DeliveryDriverId
) : IRequest<bool>;