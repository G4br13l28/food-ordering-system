using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.CustomerAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Queries;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Queries;

public class GetCustomerByEmailHandler : IRequestHandler<GetCustomerByEmailQuery, Customer?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetCustomerByEmailHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> Handle(GetCustomerByEmailQuery request, CancellationToken cancellationToken)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == request.Email, cancellationToken);
    }
}