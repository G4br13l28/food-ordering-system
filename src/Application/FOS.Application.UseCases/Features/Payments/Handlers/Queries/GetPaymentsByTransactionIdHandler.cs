using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Domain.PaymentAggregate;
using MediatR;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Queries;

public class GetPaymentsByTransactionIdHandler: IRequestHandler<GetPaymentsByTransactionIdQuery, Payment?>
{
    private readonly IFoodOrderingDbContext _context;
    public GetPaymentsByTransactionIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<Payment?> Handle(GetPaymentsByTransactionIdQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Payments.AsQueryable();
        query = query.Where(p => p.TransactionId == request.TransactionId);
        return await Task.FromResult(query.FirstOrDefault());
    }
}
