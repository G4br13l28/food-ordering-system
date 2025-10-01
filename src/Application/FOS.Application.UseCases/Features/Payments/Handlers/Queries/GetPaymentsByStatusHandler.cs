using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Domain.PaymentAggregate;
using MediatR;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Queries;

public class GetPaymentsByStatusHandler: IRequestHandler<GetPaymentsByStatusQuery, IEnumerable<Payment>>
{
    private readonly IFoodOrderingDbContext _context;
    public GetPaymentsByStatusHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Payment>> Handle(GetPaymentsByStatusQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Payments.AsQueryable();
        query = query.Where(p => p.Status == request.Status);
        return await Task.FromResult(query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList());
    }
}
