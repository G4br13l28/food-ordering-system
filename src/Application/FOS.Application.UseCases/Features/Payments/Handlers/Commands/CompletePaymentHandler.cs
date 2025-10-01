using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Payments.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Commands;

public class CompletePaymentHandler: IRequestHandler<CompletePaymentCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public CompletePaymentHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CompletePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments.FindAsync(new object[] { request.PaymentId }, cancellationToken);
        if (payment == null)
        {
            return false; // Or throw an exception if preferred
        }
        payment.MarkAsCompleted(request.TransactionId);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
