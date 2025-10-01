using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Payments.Commands;
using MediatR;

namespace FOS.Application.UseCases.Features.Payments.Handlers.Commands;

public class FailPaymentHandler: IRequestHandler<FailPaymentCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;
    public FailPaymentHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }
    public async Task<bool> Handle(FailPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments.FindAsync(new object[] { request.PaymentId }, cancellationToken);
        if (payment == null)
            throw new NotFoundException($"Payment with ID {request.PaymentId} not found");

        payment.MarkAsFailed(request.FailureReason);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
