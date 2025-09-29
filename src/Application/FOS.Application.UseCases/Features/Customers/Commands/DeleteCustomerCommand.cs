using MediatR;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Customers.Commands;

public record DeleteCustomerCommand(
    CustomerId CustomerId
) : IRequest<bool>;