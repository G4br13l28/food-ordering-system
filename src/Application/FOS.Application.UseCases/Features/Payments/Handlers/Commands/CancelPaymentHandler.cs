using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Payments.Commands;
using MediatR;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Commands;

public class CancelPaymentHandler: IRequestHandler<CancelPaymentCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;
    public CancelPaymentHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CancelPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments.FindAsync(new object[] { request.PaymentId }, cancellationToken);
        if (payment is null)
            throw new NotFoundException($"Payment with ID {request.PaymentId.Value} not found");

        payment.Cancel(); // Assuming there's a Cancel method in the Payment entity
        _context.Payments.Update(payment);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
