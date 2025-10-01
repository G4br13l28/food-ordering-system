using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.DeliveryDrivers.Queries;
using FOS.Domain.DeliveryDriverAggregate;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Queries;

public class GetAllDeliveryDriversHandler: IRequestHandler<GetAllDeliveryDriversQuery, IEnumerable<DeliveryDriver>>
{
    private readonly IFoodOrderingDbContext _context;
    public GetAllDeliveryDriversHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<DeliveryDriver>> Handle(GetAllDeliveryDriversQuery request, CancellationToken cancellationToken)
    {
        return await _context.DeliveryDrivers
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
