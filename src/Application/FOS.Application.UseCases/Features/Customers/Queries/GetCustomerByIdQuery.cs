using MediatR;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Customers.Queries;

public record GetCustomerByIdQuery(
    CustomerId CustomerId
) : IRequest<Customer?>;