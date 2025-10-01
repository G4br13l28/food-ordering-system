using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.DeliveryDrivers.Queries;
using FOS.Domain.DeliveryDriverAggregate;
using MediatR;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Queries;

public class GetDeliveryDriverByIdHandler: IRequestHandler<GetDeliveryDriverByIdQuery, DeliveryDriver?>
{
    private readonly IFoodOrderingDbContext _context;
    public GetDeliveryDriverByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<DeliveryDriver?> Handle(GetDeliveryDriverByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.DeliveryDrivers.FindAsync(new object?[] { request }, cancellationToken);
    }
}
