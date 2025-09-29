using MediatR;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Customers.Commands;

public record UpdateCustomerCommand(
    CustomerId CustomerId,
    string? FirstName = null,
    string? LastName = null,
    string? Email = null,
    string? PhoneNumber = null,
    Address? Address = null
) : IRequest<bool>;