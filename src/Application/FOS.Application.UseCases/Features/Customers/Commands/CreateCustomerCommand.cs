using MediatR;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Customers.Commands;

public record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    Address Address
) : IRequest<CustomerId>;

public record Address(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);