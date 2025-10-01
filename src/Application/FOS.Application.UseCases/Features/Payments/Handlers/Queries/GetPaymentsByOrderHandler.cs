using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Domain.PaymentAggregate;
using MediatR;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Queries;

public class GetPaymentsByOrderHandler: IRequestHandler<GetPaymentsByOrderQuery, IEnumerable<Payment>>
{
    private readonly IFoodOrderingDbContext _context;
    public GetPaymentsByOrderHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Payment>> Handle(GetPaymentsByOrderQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Payments.AsQueryable();
        query = query.Where(p => p.OrderId == request.OrderId);
        return await Task.FromResult(query.ToList());
    }
}
