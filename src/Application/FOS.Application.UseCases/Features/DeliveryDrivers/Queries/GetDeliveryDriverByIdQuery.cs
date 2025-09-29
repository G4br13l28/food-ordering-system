using MediatR;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Queries;

public record GetDeliveryDriverByIdQuery(
    DeliveryDriverId DeliveryDriverId
) : IRequest<DeliveryDriver?>;