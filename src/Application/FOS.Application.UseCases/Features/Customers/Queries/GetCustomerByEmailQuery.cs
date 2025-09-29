using MediatR;
using FOS.Domain.CustomerAggregate;

namespace FOS.Application.UseCases.Features.Customers.Queries;

public record GetCustomerByEmailQuery(
    string Email
) : IRequest<Customer?>;