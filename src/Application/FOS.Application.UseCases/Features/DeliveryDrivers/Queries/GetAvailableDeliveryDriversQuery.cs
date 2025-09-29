using MediatR;
using FOS.Domain.DeliveryDriverAggregate;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Queries;

public record GetAvailableDeliveryDriversQuery(
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<IEnumerable<DeliveryDriver>>;