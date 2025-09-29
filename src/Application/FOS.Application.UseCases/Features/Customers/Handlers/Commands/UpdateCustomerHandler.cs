using MediatR;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Commands;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Commands;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, CustomerId>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateCustomerHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerId> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer == null)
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

        await _context.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}