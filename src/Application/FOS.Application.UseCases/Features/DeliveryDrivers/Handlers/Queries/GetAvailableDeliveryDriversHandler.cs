using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.DeliveryDriverAggregate.Enums;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.DeliveryDrivers.Queries;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Queries;

public class GetAvailableDeliveryDriversHandler : IRequestHandler<GetAvailableDeliveryDriversQuery, IEnumerable<DeliveryDriver>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetAvailableDeliveryDriversHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeliveryDriver>> Handle(GetAvailableDeliveryDriversQuery request, CancellationToken cancellationToken)
    {
        return await _context.DeliveryDrivers
            .AsNoTracking()
            .Where(d => d.Status == DriverStatus.Available)
            .ToListAsync(cancellationToken);
    }
}