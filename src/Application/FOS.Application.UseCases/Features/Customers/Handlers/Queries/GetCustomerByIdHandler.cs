using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.CustomerAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Queries;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Queries;

public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, Customer?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetCustomerByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
    }
}