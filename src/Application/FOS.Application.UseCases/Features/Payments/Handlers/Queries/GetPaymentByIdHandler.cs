using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.PaymentAggregate;
using FOS.Application.UseCases.Features.Payments.Queries;
using FOS.Application.Interface.Persistence;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Queries;

public class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, Payment?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetPaymentByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);
    }
}