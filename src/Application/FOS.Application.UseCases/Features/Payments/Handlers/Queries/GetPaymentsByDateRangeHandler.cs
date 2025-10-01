using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Domain.PaymentAggregate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Queries;

public class GetPaymentsByDateRangeHandler: IRequestHandler<GetPaymentsByDateRangeQuery, IEnumerable<Payment>>
{
    private readonly IFoodOrderingDbContext _context;
    public GetPaymentsByDateRangeHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Payment>> Handle(GetPaymentsByDateRangeQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Payments.AsQueryable();
        query = query.Where(p => p.CreatedAt >= request.StartDate && p.CreatedAt <= request.EndDate);
        if (request.Status.HasValue)
        {
            query = query.Where(p => p.Status == request.Status.Value);
        }
        if (request.PaymentMethod.HasValue)
        {
            query = query.Where(p => p.PaymentMethod == request.PaymentMethod.Value);
        }
        return await Task.FromResult(query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList());
    }
}
