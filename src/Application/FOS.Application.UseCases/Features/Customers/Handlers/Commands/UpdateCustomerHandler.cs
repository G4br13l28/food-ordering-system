using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Customers.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Commands;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateCustomerHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer is null)
            throw new NotFoundException($"Customer with ID {request.CustomerId.Value} not found");

        customer.UpdateBasicInfo(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber);

        if (request.Address != null)
        {
            customer.UpdateAddress(
                request.Address.Street,
                request.Address.City,
                request.Address.State,
                request.Address.ZipCode,
                request.Address.Country);
        }

        return await _context.SaveChangesAsync(cancellationToken) > 0;

    }
}