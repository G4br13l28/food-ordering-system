using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Commands;

public class ProcessPaymentHandler : IRequestHandler<ProcessPaymentCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public ProcessPaymentHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

        if (payment == null)
            throw new NotFoundException($"Payment with ID {request.PaymentId.Value} not found");

        payment.MarkAsProcessing(request.TransactionId, request.PaymentGateway);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
