using MediatR;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Queries;

public record GetAllDeliveryDriversQuery(
    int PageNumber = 1,
    int PageSize = 10,
    DriverStatus? Status = null,
    string? SearchTerm = null
) : IRequest<IEnumerable<DeliveryDriver>>;