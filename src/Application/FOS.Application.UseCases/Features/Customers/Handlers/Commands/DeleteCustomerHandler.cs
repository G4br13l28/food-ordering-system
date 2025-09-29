using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Commands;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Commands;

public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand>
{
    private readonly IFoodOrderingDbContext _context;

    public DeleteCustomerHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer == null)
            throw new NotFoundException($"Customer with ID {request.CustomerId.Value} not found");

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync(cancellationToken);
    }
}