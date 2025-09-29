using MediatR;
using FOS.Domain.CustomerAggregate;

namespace FOS.Application.UseCases.Features.Customers.Queries;

public record GetAllCustomersQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null
) : IRequest<IEnumerable<Customer>>;