using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.CustomerAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Customers.Queries;
using AutoMapper;

namespace FOS.Application.UseCases.Features.Customers.Handlers.Queries;

public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, IEnumerable<Customer>>
{
    private readonly IFoodOrderingDbContext _context;
    IMapper _mapper;

    public GetAllCustomersHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<Customer>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Customers
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}