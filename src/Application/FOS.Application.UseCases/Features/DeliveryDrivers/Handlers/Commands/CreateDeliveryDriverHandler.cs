using MediatR;
using AutoMapper;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.DeliveryDrivers.Commands;

namespace FOS.Application.UseCases.Features.DeliveryDrivers.Handlers.Commands;

public class CreateDeliveryDriverHandler : IRequestHandler<CreateDeliveryDriverCommand, DeliveryDriverId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public CreateDeliveryDriverHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DeliveryDriverId> Handle(CreateDeliveryDriverCommand request, CancellationToken cancellationToken)
    {
        var deliveryDriver = _mapper.Map<DeliveryDriver>(request);

        _context.DeliveryDrivers.Add(deliveryDriver);
        await _context.SaveChangesAsync(cancellationToken);

        return deliveryDriver.Id;
    }
}