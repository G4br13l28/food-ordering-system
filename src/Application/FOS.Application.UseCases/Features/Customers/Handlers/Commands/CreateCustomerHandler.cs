using MediatR;
using AutoMapper;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Commands;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Commands;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, CustomerId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public CreateCustomerHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CustomerId> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = _mapper.Map<Customer>(request);

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}